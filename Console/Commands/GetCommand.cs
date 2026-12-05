using UnityEngine;


public sealed class GetCommand : IConsoleCommand
{
    public string Name => "get";
    public string Usage => "get <name> | get <target> <member>";
    public string Description => "Reads dictionary variable or member value.";

    public string Execute(string[] args, ConsoleContext context)
    {
        if (args.Length == 1)
        {
            if (!context.Variables.TryGetValue(args[0], out object value))
            {
                context.PrintError($"Variable '{args[0]}' not found.");
                return null;
            }

            // context.Print($"{args[0]} = {Format(value)} ({Describe(value)}");
            // Format and Describe are helpers
            return null;
        }

        if (args.Length == 2)
        {
            if (!context.Variables.TryGetValue(args[0], out object targetValue)
                || targetValue is not GameObject target)
            {
                context.PrintError($"Target '{args[0]}' is not a GameObject variable.");
                return null;
            }

            if (!MemberReflection.TryResolveMember(target, args[1], out MemberAccessor accessor, out string resolveError))
            {
                context.PrintError(resolveError);
                return null;
            }

            // context.Print($"{args[0]}.{args[1]} = {Format(accessor.Get())} ({accessor.Type.Name})");
            return null;
        }

        context.PrintError(Usage);
        return null;
    }
}
