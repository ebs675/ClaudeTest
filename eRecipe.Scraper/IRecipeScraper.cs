using eRecipe.Scraper.Models;

namespace eRecipe.Scraper;

public interface IRecipeScraper
{
    /// <summary>
    /// Returns true if the page at <paramref name="url"/> contains a schema.org Recipe.
    /// </summary>
    Task<bool> HasRecipeAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Scrapes the page at <paramref name="url"/> and returns a <see cref="ScrapedRecipe"/>,
    /// or <c>null</c> if no recipe could be found.
    /// </summary>
    Task<ScrapedRecipe?> ScrapeAsync(string url, CancellationToken cancellationToken = default);
}
