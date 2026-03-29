using eRecipe.Shared.Models;
using System.Net.Http.Json;

namespace eRecipe.Client.Services;

public class RecipeScraperService(HttpClient http)
{
    public async Task<ScrapedRecipe?> ScrapeAsync(string url)
    {
        var response = await http.PostAsJsonAsync("api/recipescraper", new ScrapeRequest { Url = url });

        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<ScrapedRecipe>();

        return null;
    }
}
