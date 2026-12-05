using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;


/// <summary>
/// 
/// </summary>

public class Console : MonoBehaviour
{
    public static Console Instance { get; private set; }
    public bool IsOpen { get; }

    [System.Serializable]
    class LogBufferSettings
    {
        // should this have a modifier? a keyword? should this live elsewhere?
    }

    [SerializeField] private LogBufferSettings logBufferSettings;
    [SerializeField] private UnityEvent onOpened;
    [SerializeField] private UnityEvent onClosed;

    public LogBuffer Buffer { get; } // Fires Csharp event Action BufferChanged after append/clear
    public IReadOnlyDictionary<string, IConsoleCommand> Commands { get; }
    public IReadOnlyDictionary<string, IConsoleValueCommand> ValueCommands { get; }
    // Csharp + Unity Events Opened and Closed

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Log.Warn(this,
                "Multiple instances found, only one expected per " +
                "scene. Destroying duplicate.",
                Log.Level.Critical
            );
            Destroy(this);
            return;
        }
        
        Instance = this;

        // Construct LogBuffer
    }

    private void OnEnable()
    {
        // Application.logMessageReceived += LogBuffer.AppendLog;
    }
    private void OnDisable() { }
    private void OnDestroy() { /* Instance is this? Set null */ }

    public void Open() { } // nop if already open, find and cache, fire Opened/onOpened.

    public void Close() { }

    public void Toggle() { }

    public void Execute(string input)
    {
        // Trim
        // Nop on empty
        // Tokenize
        // Lookup
    }

    public void Register(IConsoleCommand command) { }

    public void Deregister(string name) { }

    public void RegisterValue(IConsoleValueCommand command) { }
}
