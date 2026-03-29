namespace eRecipe.BatchWorker.Services;

public interface ISampleService
{
    Task ProcessAsync(CancellationToken cancellationToken);
}
