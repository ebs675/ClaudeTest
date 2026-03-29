using eRecipe.Scraper.Models;
using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace eRecipe.Scraper;

public class RecipeScraperService(HttpClient httpClient, ILogger<RecipeScraperService> logger) : IRecipeScraper
{
    public async Task<bool> HasRecipeAsync(string url, CancellationToken cancellationToken = default)
    {
        var recipe = await ScrapeAsync(url, cancellationToken);
        return recipe is not null;
    }

    public async Task<ScrapedRecipe?> ScrapeAsync(string url, CancellationToken cancellationToken = default)
    {
        try
        {
            var html = await httpClient.GetStringAsync(url, cancellationToken);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var scriptNodes = doc.DocumentNode.SelectNodes("//script[@type='application/ld+json']");
            if (scriptNodes is null)
            {
                logger.LogDebug("No JSON-LD script tags found at {Url}", url);
                return null;
            }

            foreach (var node in scriptNodes)
            {
                var json = node.InnerText.Trim();
                if (string.IsNullOrEmpty(json)) continue;

                try
                {
                    using var document = JsonDocument.Parse(json);
                    var root = document.RootElement;

                    if (root.ValueKind == JsonValueKind.Array)
                    {
                        // Some sites emit a top-level JSON-LD array
                        foreach (var item in root.EnumerateArray())
                        {
                            var result = TryParseRecipeElement(item, url);
                            if (result is not null) return result;
                        }
                    }
                    else if (root.ValueKind == JsonValueKind.Object)
                    {
                        // Handle @graph array (some sites wrap all schema objects in a graph)
                        if (root.TryGetProperty("@graph", out var graph) && graph.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var item in graph.EnumerateArray())
                            {
                                var result = TryParseRecipeElement(item, url);
                                if (result is not null) return result;
                            }
                        }
                        else
                        {
                            var result = TryParseRecipeElement(root, url);
                            if (result is not null) return result;
                        }
                    }
                }
                catch (JsonException ex)
                {
                    logger.LogDebug(ex, "Failed to parse JSON-LD block at {Url}", url);
                }
            }

            logger.LogDebug("No schema.org Recipe found at {Url}", url);
            return null;
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "HTTP error fetching {Url}", url);
            return null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error scraping {Url}", url);
            return null;
        }
    }

    private static bool IsRecipeType(JsonElement element)
    {
        if (!element.TryGetProperty("@type", out var typeElement)) return false;

        return typeElement.ValueKind switch
        {
            JsonValueKind.String => string.Equals(typeElement.GetString(), "Recipe", StringComparison.OrdinalIgnoreCase),
            JsonValueKind.Array => typeElement.EnumerateArray()
                .Any(t => string.Equals(t.GetString(), "Recipe", StringComparison.OrdinalIgnoreCase)),
            _ => false
        };
    }

    private static ScrapedRecipe? TryParseRecipeElement(JsonElement element, string url)
    {
        if (!IsRecipeType(element)) return null;

        return new ScrapedRecipe
        {
            SourceUrl = url,
            Name = GetString(element, "name") ?? string.Empty,
            Description = GetString(element, "description"),
            Author = ParseAuthor(element),
            Images = ParseImages(element),
            PrepTime = GetString(element, "prepTime"),
            CookTime = GetString(element, "cookTime"),
            TotalTime = GetString(element, "totalTime"),
            Yield = ParseYield(element),
            Category = GetString(element, "recipeCategory"),
            Cuisine = GetString(element, "recipeCuisine"),
            Keywords = GetString(element, "keywords"),
            Ingredients = ParseStringList(element, "recipeIngredient"),
            Instructions = ParseInstructions(element)
        };
    }

    private static string? GetString(JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out var value)) return null;

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Array => value.GetArrayLength() > 0
                ? value[0].GetString()
                : null,
            _ => null
        };
    }

    private static string? ParseAuthor(JsonElement element)
    {
        if (!element.TryGetProperty("author", out var author)) return null;

        return author.ValueKind switch
        {
            JsonValueKind.String => author.GetString(),
            JsonValueKind.Object => author.TryGetProperty("name", out var name) ? name.GetString() : null,
            JsonValueKind.Array when author.GetArrayLength() > 0 =>
                author[0].ValueKind == JsonValueKind.Object && author[0].TryGetProperty("name", out var n)
                    ? n.GetString()
                    : author[0].GetString(),
            _ => null
        };
    }

    private static List<string> ParseImages(JsonElement element)
    {
        if (!element.TryGetProperty("image", out var image)) return [];

        return image.ValueKind switch
        {
            JsonValueKind.String => image.GetString() is { } s ? [s] : [],
            JsonValueKind.Array => image.EnumerateArray()
                .Select(i => i.ValueKind == JsonValueKind.Object
                    ? (i.TryGetProperty("url", out var u) ? u.GetString() : null)
                    : i.GetString())
                .OfType<string>()
                .ToList(),
            JsonValueKind.Object => image.TryGetProperty("url", out var url) && url.GetString() is { } imgUrl
                ? [imgUrl]
                : [],
            _ => []
        };
    }

    private static string? ParseYield(JsonElement element)
    {
        if (!element.TryGetProperty("recipeYield", out var yield)) return null;

        return yield.ValueKind switch
        {
            JsonValueKind.String => yield.GetString(),
            JsonValueKind.Array when yield.GetArrayLength() > 0 => yield[0].GetString(),
            _ => null
        };
    }

    private static List<string> ParseStringList(JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out var array)) return [];
        if (array.ValueKind != JsonValueKind.Array) return [];

        return array.EnumerateArray()
            .Select(i => i.GetString())
            .OfType<string>()
            .ToList();
    }

    private static List<string> ParseInstructions(JsonElement element)
    {
        if (!element.TryGetProperty("recipeInstructions", out var instructions)) return [];

        // Can be a plain string, array of strings, or array of HowToStep objects
        if (instructions.ValueKind == JsonValueKind.String)
            return [instructions.GetString()!];

        if (instructions.ValueKind != JsonValueKind.Array) return [];

        var result = new List<string>();
        foreach (var item in instructions.EnumerateArray())
        {
            if (item.ValueKind == JsonValueKind.String)
            {
                if (item.GetString() is { } s) result.Add(s);
            }
            else if (item.ValueKind == JsonValueKind.Object)
            {
                // HowToStep or HowToSection
                if (item.TryGetProperty("text", out var text) && text.GetString() is { } t)
                    result.Add(t);
                else if (item.TryGetProperty("itemListElement", out var subSteps) &&
                         subSteps.ValueKind == JsonValueKind.Array)
                {
                    // HowToSection with nested steps
                    foreach (var step in subSteps.EnumerateArray())
                    {
                        if (step.TryGetProperty("text", out var stepText) && stepText.GetString() is { } st)
                            result.Add(st);
                    }
                }
            }
        }
        return result;
    }
}
