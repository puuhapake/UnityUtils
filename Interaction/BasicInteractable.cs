using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class BasicInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private bool canInteract = true;
    [SerializeField] private InputActionReference action = null;
    [SerializeField] private string prompt = "{key} Interact";
    [SerializeField] private bool overrideRange = false;
    [SerializeField] private float range = 0;
    [SerializeField] private bool isContinuous;

    [Space]
    public UnityEvent onInteract;

    private Interaction interaction;
    private List<Interaction> list;

    bool IInteractable.CanInteract => canInteract;

    public IList<Interaction> Interactions()
    {
        if (interaction == null)
        {
            interaction = new Interaction();
            list = new()
            {
                interaction
            };
        }

        interaction.action = action;
        interaction.overrideRange = overrideRange;
        interaction.range = range;
        interaction.prompt = prompt;
        interaction.isContinuous = isContinuous;
        interaction.canInteract = canInteract;

        if (interaction.events.Count == 0)
        {
            interaction.events.Add(onInteract);
        }
        else
        {
            interaction.events[0] = onInteract;
        }

        return list;
    }
}
