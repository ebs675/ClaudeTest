using eRecipe.BatchWorker.Commands;
using eRecipe.BatchWorker.Services;

namespace eRecipe.BatchWorker.Extensions;

public static class BatchWorkerServiceExtensions
{
    public static IServiceCollection AddBatchWorkerServices(this IServiceCollection services)
    {
        // Register services
        services.AddSingleton<ISampleService, SampleService>();

        // Register commands — add new ICommand implementations here
        services.AddSingleton<ICommand, SampleCommand>();

        return services;
    }
}
