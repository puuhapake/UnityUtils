using System;
using System.Collections.Generic;

using UnityEngine;


public sealed class LogBuffer
{
    public LogBuffer(int maxEntries = 200) { }
    public IReadOnlyList<LogEntry> Entries { get; }
    public event Action Changed;

    public void AppendLog(string message, string stackTrace, LogType type) { }
    public void AppendUser(string message, LogType type) { } // does not coalesce
    public void Clear() { }
    public void MarkAllSeen() { }
}
