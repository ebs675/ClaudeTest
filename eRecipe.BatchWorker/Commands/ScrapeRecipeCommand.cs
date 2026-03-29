using eRecipe.BatchWorker.Services;
using eRecipe.Scraper.Models;

namespace eRecipe.BatchWorker.Commands;

public class ScrapeRecipeCommand(IScrapeRecipeService scrapeService, ILogger<ScrapeRecipeCommand> logger) : ICommand
{
    public string Name => "scrape";
    public string Description => "Scrapes a recipe from a URL. Usage: scrape <url>";

    public async Task ExecuteAsync(string[] args, CancellationToken cancellationToken)
    {
        var url = args.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(url))
        {
            logger.LogError("No URL provided. Usage: scrape <url>");
            return;
        }

        var recipe = await scrapeService.ScrapeAsync(url, cancellationToken);

        if (recipe is null)
        {
            Console.WriteLine($"No recipe found at: {url}");
            return;
        }

        PrintRecipe(recipe);
    }

    private static void PrintRecipe(ScrapedRecipe recipe)
    {
        Console.WriteLine();
        Console.WriteLine($"  Name:        {recipe.Name}");

        if (!string.IsNullOrEmpty(recipe.Author))
            Console.WriteLine($"  Author:      {recipe.Author}");
        if (!string.IsNullOrEmpty(recipe.Description))
            Console.WriteLine($"  Description: {recipe.Description}");
        if (!string.IsNullOrEmpty(recipe.TotalTime))
            Console.WriteLine($"  Total Time:  {recipe.TotalTime}");
        if (!string.IsNullOrEmpty(recipe.PrepTime))
            Console.WriteLine($"  Prep Time:   {recipe.PrepTime}");
        if (!string.IsNullOrEmpty(recipe.CookTime))
            Console.WriteLine($"  Cook Time:   {recipe.CookTime}");
        if (!string.IsNullOrEmpty(recipe.Yield))
            Console.WriteLine($"  Yield:       {recipe.Yield}");
        if (!string.IsNullOrEmpty(recipe.Cuisine))
            Console.WriteLine($"  Cuisine:     {recipe.Cuisine}");
        if (!string.IsNullOrEmpty(recipe.Category))
            Console.WriteLine($"  Category:    {recipe.Category}");

        if (recipe.Images.Count > 0)
        {
            Console.WriteLine($"  Images:");
            foreach (var image in recipe.Images)
                Console.WriteLine($"    - {image}");
        }

        if (recipe.Ingredients.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("  Ingredients:");
            foreach (var ingredient in recipe.Ingredients)
                Console.WriteLine($"    - {ingredient}");
        }

        if (recipe.Instructions.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("  Instructions:");
            for (var i = 0; i < recipe.Instructions.Count; i++)
                Console.WriteLine($"    {i + 1}. {recipe.Instructions[i]}");
        }

        Console.WriteLine();
        Console.WriteLine($"  Source: {recipe.SourceUrl}");
        Console.WriteLine();
    }
}
