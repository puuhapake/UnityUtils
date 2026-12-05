using UnityEngine;


public class LogEntry
{
    public string message;

    public LogType type;
    public bool userSourced;

    public int count;
    public bool unseen;
    public float firstTimestamp;
    public float lastTimestamp;

    public string stackTrace;
}
