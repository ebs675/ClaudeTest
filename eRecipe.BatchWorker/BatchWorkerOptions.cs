namespace eRecipe.BatchWorker;

public class BatchWorkerOptions
{
    public bool IsHelp { get; }
    public string CommandName { get; }
    public string[] CommandArgs { get; }

    public BatchWorkerOptions(string[] args)
    {
        IsHelp = args.Length == 0 || args[0] is "--help" or "-h";
        CommandName = !IsHelp ? args[0] : string.Empty;
        CommandArgs = args.Length > 1 ? args[1..] : [];
    }
}
