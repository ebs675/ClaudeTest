namespace eRecipe.Scraper.Models;

public class ScrapedRecipe
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Author { get; set; }
    public List<string> Images { get; set; } = [];
    public string? PrepTime { get; set; }
    public string? CookTime { get; set; }
    public string? TotalTime { get; set; }
    public string? Yield { get; set; }
    public string? Category { get; set; }
    public string? Cuisine { get; set; }
    public string? Keywords { get; set; }
    public List<string> Ingredients { get; set; } = [];
    public List<string> Instructions { get; set; } = [];
    public string SourceUrl { get; set; } = string.Empty;
}
