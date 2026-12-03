using UnityEngine;


/// <summary>
/// 
/// </summary>

public static class Log
{
    public enum Level
    {
        None,
        Less,
        Normal,
        Verbose
    }

    public static Level CurrentLevel = Level.Normal;

    public static void Error(string message, Level level = Level.Normal)
    {
        Message(message, level, LogType.Error);
    }
    
    public static void Warn(string message, Level level = Level.Normal)
    {
        Message(message, level, LogType.Warning);
    }

    public static void Assert(string message, Level level = Level.Normal)
    {
        Message(message, level, LogType.Assert);
    }

    public static void Message(string message, Level level = Level.Normal, LogType type = LogType.Log)
    {
        if (CurrentLevel == Level.None || level > CurrentLevel)
        {
            return;
        }

        DebugMessage(message, type);
    }

    public static void Message(string brief, string verbose, LogType type)
    {
        if (CurrentLevel == Level.None)
        {
            return;
        }

        bool isVerbose = CurrentLevel == Level.Verbose;
        string message = isVerbose ? verbose : brief;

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
