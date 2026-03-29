using Microsoft.Extensions.DependencyInjection;

namespace eRecipe.Core.Extensions;

public static class CoreServiceExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        // Register core application services here

        return services;
    }
}
