using Microsoft.Extensions.DependencyInjection;

namespace eRecipe.Scraper.Extensions;

public static class ScraperServiceExtensions
{
    public static IServiceCollection AddRecipeScraper(this IServiceCollection services)
    {
        services.AddHttpClient<IRecipeScraper, RecipeScraperService>(client =>
        {
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (compatible; eRecipeScraper/1.0)");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        return services;
    }
}
