using eRecipe.BatchWorker.Commands;

namespace eRecipe.BatchWorker;

public class Worker(
    IEnumerable<ICommand> commands,
    BatchWorkerOptions options,
    IHostApplicationLifetime lifetime,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            if (options.IsHelp)
            {
                PrintHelp();
                return;
            }

            var command = commands.FirstOrDefault(c =>
                string.Equals(c.Name, options.CommandName, StringComparison.OrdinalIgnoreCase));

            if (command is null)
            {
                logger.LogError("Unknown command: '{Command}'. Run with --help to see available commands.", options.CommandName);
                return;
            }

            logger.LogInformation("Executing command: {Command}", command.Name);
            await command.ExecuteAsync(options.CommandArgs, stoppingToken);
            logger.LogInformation("Command '{Command}' completed.", command.Name);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Command '{Command}' failed.", options.CommandName);
        }
        finally
        {
            lifetime.StopApplication();
        }
    }

    private void PrintHelp()
    {
        Console.WriteLine();
        Console.WriteLine("eRecipe.BatchWorker — available commands:");
        Console.WriteLine();

        foreach (var command in commands.OrderBy(c => c.Name))
        {
            Console.WriteLine($"  {command.Name,-20} {command.Description}");
        }

        Console.WriteLine();
        Console.WriteLine("Usage: eRecipe.BatchWorker <command> [args...]");
        Console.WriteLine("       eRecipe.BatchWorker --help");
        Console.WriteLine();
    }
}
