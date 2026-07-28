using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

using System;
using System.Collections.Generic;


/// <summary>
/// 
/// </summary>
[Serializable]
public class Interaction
{
    public InputActionReference action;
    public float range = float.NaN;
    public string prompt = string.Empty;

    public bool isContinuous;
    public bool canInteract = true;

    public List<UnityEvent> events = new();

    [NonSerialized]
    private int index = 0;

    public void Invoke()
    {
        if (events == null || events.Count == 0)
        {
            return;
        }

        events[index]?.Invoke();

        if (events.Count > 1)
        {
            index = (index + 1) % events.Count;
        }
    }
}
