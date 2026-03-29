using eRecipe.BatchWorker.Commands;
using eRecipe.BatchWorker.Services;
using eRecipe.Scraper.Extensions;

namespace eRecipe.BatchWorker.Extensions;

public static class BatchWorkerServiceExtensions
{
    public static IServiceCollection AddBatchWorkerServices(this IServiceCollection services)
    {
        // Infrastructure
        services.AddHttpClient();
        services.AddRecipeScraper();

        // Services
        services.AddSingleton<ISampleService, SampleService>();
        services.AddSingleton<IScrapeRecipeService, ScrapeRecipeService>();

        // Commands — add new ICommand implementations here
        services.AddSingleton<ICommand, SampleCommand>();
        services.AddSingleton<ICommand, ScrapeRecipeCommand>();

        return services;
    }
}
