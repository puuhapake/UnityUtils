using System.Collections.Generic;

/// <summary>
/// 
/// </summary>

public interface IInteractable
{
    bool CanInteract { get; }
    IList<Interaction> Interactions();
}
