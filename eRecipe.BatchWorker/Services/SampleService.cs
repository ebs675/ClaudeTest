namespace eRecipe.BatchWorker.Services;

public class SampleService(ILogger<SampleService> logger) : ISampleService
{
    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("SampleService: starting batch process.");

        // Simulate async work
        await Task.Delay(500, cancellationToken);

        logger.LogInformation("SampleService: batch process complete.");
    }
}
