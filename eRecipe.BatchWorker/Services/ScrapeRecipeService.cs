using eRecipe.Scraper;
using eRecipe.Scraper.Models;

namespace eRecipe.BatchWorker.Services;

public class ScrapeRecipeService(IRecipeScraper scraper, ILogger<ScrapeRecipeService> logger) : IScrapeRecipeService
{
    public async Task<ScrapedRecipe?> ScrapeAsync(string url, CancellationToken cancellationToken)
    {
        logger.LogInformation("Checking for recipe at {Url}", url);

        var recipe = await scraper.ScrapeAsync(url, cancellationToken);

        if (recipe is null)
            logger.LogWarning("No recipe found at {Url}", url);
        else
            logger.LogInformation("Recipe found: {Name}", recipe.Name);

        return recipe;
    }
}
