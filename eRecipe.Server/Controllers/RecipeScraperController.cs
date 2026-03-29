using eRecipe.Scraper;
using eRecipe.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace eRecipe.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipeScraperController(IRecipeScraper scraper) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ScrapedRecipe>> Scrape(
        [FromBody] ScrapeRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
            return BadRequest("A URL is required.");

        var recipe = await scraper.ScrapeAsync(request.Url, cancellationToken);

        if (recipe is null)
            return NotFound($"No recipe found at: {request.Url}");

        return Ok(recipe);
    }
}
