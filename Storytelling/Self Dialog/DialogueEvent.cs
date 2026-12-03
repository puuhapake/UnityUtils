using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine;

/// <summary>
/// Unity Event class for displaying specific dialogue.
/// </summary>
public class DialogueEvent : MonoBehaviour
{
    [SerializeField] private List<DialogueMessage> messages = new();
    [SerializeField] private UnityEvent onDialogueCompleted;         

    public void TriggerDialogue()
    {
        if (messages.Count <= 0)
            return;

        DialogueManager.Instance.StartDialogue(messages);
        DialogueManager.Instance.OnDialogueCompleted.AddListener(() =>
        {
            Debug.Log($"DialogueEvent {name} ended.");
            onDialogueCompleted?.Invoke();
        });
    }
        
    public List<DialogueMessage> Messages => messages;
}