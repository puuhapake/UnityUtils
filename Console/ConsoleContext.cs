using System.Collections.Generic;


public sealed class ConsoleContext
{
    public Dictionary<string, object> Variables { get; }
    public IReadOnlyDictionary<string, IConsoleCommand> Commands { get; }
    public IReadOnlyDictionary<string, IConsoleValueCommand> ValueCommands { get; }
    
    public ConsoleContext(LogBuffer buffer,
        IReadOnlyDictionary<string, IConsoleCommand> commands,
        IReadOnlyDictionary<string, IConsoleValueCommand> valueCommands,
        Dictionary<string, object> variables,
        Console console)
    {
        Commands = commands;
        ValueCommands = valueCommands;
        Variables = variables;
    }

    public void Print(string message) { } // appends a LogEntry with userSourced=true, correct logType
    public void PrintError(string message) { }
    public void Clear() { } // empty the log buffer
    public void Close() { } // Console.Close()

    public bool TryEvaluateValueCommand(string name, string[] args, out object value, out string output)
    {
        // look up by name and call TryEvaluate
        throw new System.NotImplementedException();
    }
}
