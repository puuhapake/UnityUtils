public interface IConsoleValueCommand
{
    string Name { get; }
    string Usage { get; }
    string Description { get; }

    bool TryEvaluate(
        string[] args,
        ConsoleContext context,
        out object value,
        out string output
    );
}
