using eRecipe.Scraper.Models;

namespace eRecipe.BatchWorker.Services;

public interface IScrapeRecipeService
{
    Task<ScrapedRecipe?> ScrapeAsync(string url, CancellationToken cancellationToken);
}
