using eRecipe.BatchWorker.Services;

namespace eRecipe.BatchWorker.Commands;

public class SampleCommand(ISampleService sampleService, ILogger<SampleCommand> logger) : ICommand
{
    public string Name => "sample";
    public string Description => "Runs the sample batch process.";

    public async Task ExecuteAsync(string[] args, CancellationToken cancellationToken)
    {
        logger.LogInformation("SampleCommand executing with args: [{Args}]", string.Join(", ", args));
        await sampleService.ProcessAsync(cancellationToken);
    }
}
