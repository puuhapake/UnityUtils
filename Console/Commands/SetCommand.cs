using System;
using System.Globalization;

using Unity.Properties;
using UnityEngine;


public sealed class SetCommand : IConsoleCommand
{
    public string Name => "set";
    public string Usage => "set <name> = <value> | set <target> <member> = <value>";
    public string Description => "Stores a value in the dictionary or writes a member on a scene target.";

    public string Execute(string[] args, ConsoleContext context)
    {
        string input = string.Join(" ", args);
        int eq = input.IndexOf('=');
        if (eq < 0)
        {
            context.PrintError(Usage);
            return null;
        }

        string lhs = input[..eq].Trim();
        string rhs = input[(eq + 1)..].Trim();
        if (rhs.Length == 0)
        {
            context.PrintError(Usage);
            return null;
        }

        string[] tokens = lhs.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length == 1)
        {
            if (!TryEvaluateValue(rhs, context, out object value))
            {
                return null;
            }

            context.Variables[tokens[0]] = value;
            return null;
        }

        if (tokens.Length == 2)
        {
            return WriteMember(tokens[0], tokens[1], rhs, context);
        }

        context.PrintError(Usage);
        return null;
    }

    private bool TryEvaluateValue(string rhs, ConsoleContext ctx, out object value)
    {
        value = null;

        if (rhs.Length > 1 && rhs[0] == '$')
        {
            string name = rhs[1..];
            if (!ctx.Variables.TryGetValue(name, out object existing))
            {
                ctx.PrintError($"Variable '{name}' not found.");
                return false;
            }

            value = existing;
            return true;
        }

        if (rhs.StartsWith("find(", StringComparison.Ordinal) && rhs.EndsWith(")", StringComparison.Ordinal))
        {
            string paramsString = rhs[5..^1];
            if (!FindCommand.TryEvaluateParams(paramsString, ctx, out value, out string output))
            {
                return false;
            }
            if (!string.IsNullOrEmpty(output))
            {
                ctx.Print(output);
            }
            return true;
        }

        if (rhs == "null")
        {
            return true;
        }

        if (bool.TryParse(rhs, out bool boolValue))
        {
            value = boolValue;
            return true;
        }

        if (int.TryParse(rhs, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
        {
            value = intValue;
            return true;
        }

        if (float.TryParse(rhs, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
        {
            value = floatValue;
            return true;
        }

        value = rhs;
        return true;
    }

    private string WriteMember(string targetName, string memberName, string rhs, ConsoleContext ctx)
    {
        if (!ctx.Variables.TryGetValue(targetName, out object targetValue) || targetValue is not GameObject target)
        {
            ctx.PrintError($"Target '{targetName}' is not a GameObject variable.");
            return null;
        }

        if (!MemberReflection.TryResolveMember(target, memberName, out MemberAccessor accessor, out string resolveError))
        {
            ctx.PrintError(resolveError);
            return null;
        }

        /*
        if (!TypeConversion.TryParse(rhs, accessor.Type, out object coerced))
        {
            ctx.PrintError($"Cannot set '{memberName}': expected {accessor.Type.Name}, got '{rhs}'.");
            return null;
        }

        accessor.Set(coerced);
        */
        return null;
    }
}

// public static TypeConversion helper
