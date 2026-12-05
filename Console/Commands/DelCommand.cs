using UnityEngine;


/// <summary>
/// Deletes a user-saved console variable.
/// </summary>

public sealed class DelCommand : IConsoleCommand
{
    public string Name => "del";
    public string Usage => "del <name>";
    public string Description => "Deletes a saved variable by name.";

    public string Execute(string[] args, ConsoleContext context)
    {
        if (args.Length != 1)
        {
            context.PrintError(Usage);
            return null;
        }

        if (!context.Variables.Remove(args[0]))
        {
            context.PrintError($"Variable '{args[0]}' not found.");
        }

        return null;
    }
}
