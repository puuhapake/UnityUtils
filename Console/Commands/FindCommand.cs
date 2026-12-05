using System.Collections.Generic;

using UnityEngine;


public sealed class FindCommand : IConsoleValueCommand
{
    public string Name => "find";
    public string Usage => "find(key=value [, key=value]*)";
    public string Description => "Finds a GameObject by tag and/or name. Keys: tag, name.";

    public bool TryEvaluate(string[] args, ConsoleContext ctx, out object value, out string output)
    {
        if (args.Length != 1)
        {
            ctx.PrintError(Usage);
            value = null;
            output = null;
            return false;
        }

        return TryEvaluateParams(args[0], ctx, out value, out output);
    }

    public static bool TryEvaluateParams(string paramsString, ConsoleContext ctx, out object value, out string output)
    {
        value = null;
        output = null;

        if (!TryParseParams(paramsString, ctx, out string tag, out string name))
        {
            return false;
        }

        if (tag == null && name == null)
        {
            ctx.PrintError("find requires at least one parameter.");
            return false;
        }

        List<GameObject> matches = ResolveMatches(tag, name);

        if (matches.Count == 0)
        {
            ctx.PrintError("find: 0 matches.");
            return true;
        }

        value = matches[0];

        if (matches.Count == 1)
        {
            return true;
        }

        output = FormatAlternatives(matches);
        return true;
    }

    private static bool TryParseParams(string input, ConsoleContext ctx, out string tag, out string name)
    {
        tag = null;
        name = null;

        foreach (string pair in input.Split(','))
        {
            int eq = pair.IndexOf('=');
            if (eq < 0)
            {
                ctx.PrintError($"find: malformed parameter '{pair.Trim()}'.");
                return false;
            }

            string key = pair[..eq].Trim();
            string val = pair[(eq + 1)..].Trim().Trim('"');

            switch (key)
            {
                case "tag":
                    tag = val;
                    break;
                case "name":
                    name = val;
                    break;
                default:
                    ctx.PrintError($"find: unknown parameter '{key}'.");
                    return false;
            }
        }

        return true;
    }

    private static List<GameObject> ResolveMatches(string tag, string name)
    {
        throw new System.NotImplementedException();
    }

    private static string FormatAlternatives(List<GameObject> matches)
    {
        throw new System.NotImplementedException();
    }
}
