using UnityEngine;


/// <summary>
/// 
/// </summary>

public static class Log
{
    public enum Level
    {
        None,
        Critical,
        Normal,
        Verbose
    }

    public static Level CurrentLevel = Level.Normal;

    public static void Error(Object t = null, string message = "", Level level = Level.Normal)
    {
        Message(t, message, level, LogType.Error);
    }
    
    public static void Warn(Object t = null, string message = "", Level level = Level.Normal)
    {
        Message(t, message, level, LogType.Warning);
    }

    public static void Assert(Object t = null, string message = "", Level level = Level.Normal)
    {
        Message(t, message, level, LogType.Assert);
    }

    private static string GetPrefix(Object t, string message)
    {
        if (t == null)
        {
            return message;
        }

        return $"{t.GetType().Name} on {t.name}: {message}";
    }

    public static void Message(Object t = null, string message = "", Level level = Level.Normal, LogType type = LogType.Log)
    {
        if (CurrentLevel == Level.None || level > CurrentLevel)
        {
            return;
        }

        message = GetPrefix(t, message);
        DebugMessage(message, type);
    }

    public static void Message(Object t, string brief, string verbose, LogType type = LogType.Log)
    {
        if (CurrentLevel == Level.None)
        {
            return;
        }

        bool isVerbose = CurrentLevel == Level.Verbose;
        string message = isVerbose ? verbose : brief;

        message = GetPrefix(t, message);
        DebugMessage(message, type);
    }

    private static void DebugMessage(string message, LogType type)
    {
        switch (type)
        {
            case LogType.Error:
                Debug.LogError(message);
                break;

            case LogType.Warning:
                Debug.LogWarning(message);
                break;

            case LogType.Assert:
                Debug.LogAssertion(message);
                break;

            default:
            case LogType.Log:
                Debug.Log(message);
                break;
        }
    }
}
