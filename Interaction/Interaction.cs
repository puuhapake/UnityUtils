using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

using System;
using System.Collections.Generic;


/// <summary>
/// Describes an interaction. Leave fields blank for defaults.
/// </summary>
[Serializable]
public class Interaction
{
    public InputActionReference action;
    public bool overrideRange = false;
    public float range = float.NaN;

    public bool isContinuous;
    public bool canInteract = true;

    [Header("Fail State")]
    public string failPrompt = string.Empty;
    [Space] public UnityEvent onInteractFailed = new();

    public List<InteractionEvent> events = new();

    [NonSerialized]
    private int index = 0;

    public string Prompt()
    {
        if (events == null || events.Count == 0 || index >= events.Count)
        {
            return string.Empty;
        }
        return events[index].prompt;
    }

    public void Invoke()
    {
        if (events == null || events.Count == 0)
        {
            return;
        }

        events[index]?.onInteract?.Invoke();

        if (events.Count > 1)
        {
            index = (index + 1) % events.Count;
        }
    }

    [Serializable]
    public class InteractionEvent
    {
        public string prompt = string.Empty;
        public UnityEvent onInteract = new();
    }
}
