using UnityEngine;

using System.Collections.Generic;


/// <summary>
/// 
/// </summary>

public class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField] private bool canInteract = true;
    [SerializeField] private List<Interaction> interactions = new();

    bool IInteractable.CanInteract => canInteract;
    public IList<Interaction> Interactions() => interactions;

    public void CanInteract(bool value)
    {
        canInteract = value;
    }

    public void EnableInteraction(int index) => ToggleInteractionAt(index, true);
    public void DisableInteraction(int index) => ToggleInteractionAt(index, false);

    public void ToggleInteractionAt(int index, bool value)
    {
        if (index < 0 || index >= interactions.Count)
        {
            return;
        }

        interactions[index].canInteract = value;
    }

    public void InteractAt(int index)
    {
        if (index < 0 || index >= interactions.Count)
        {
            return;
        }

        interactions[index]?.Invoke();
    }
}
