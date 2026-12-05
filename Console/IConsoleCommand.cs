public interface IConsoleCommand
{
    string Name { get; }
    string Usage { get; }
    string Description { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="args">Excludes command name</param>
    /// <param name="context"></param>
    string Execute(
        string[] args,
        ConsoleContext context
    );
}
