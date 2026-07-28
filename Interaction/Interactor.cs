using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

using System.Text;
using System.Collections.Generic;

/// <summary>
/// 
/// </summary>

public class Interactor : MonoBehaviour
{
    [SerializeField] private float defaultRange = 5f;
    [SerializeField] private float maximumRange = 15f;
    [SerializeField] private LayerMask ignoreRaycast = 4;

    [SerializeField] private TextMeshProUGUI interactText = default;

    private void Update()
    {
        if (!Physics.Raycast(transform.position, transform.forward,
            out RaycastHit hit, maximumRange, ~ignoreRaycast))
        {
            ClearPrompt();
            return;
        }

        if (!hit.collider.TryGetComponent(out IInteractable interactable) 
            || !interactable.CanInteract)
        {
            ClearPrompt();
            return;
        }

        var interactions = interactable.Interactions();
        if (interactions == null || interactions.Count == 0)
        {
            ClearPrompt();
            return;
        }

        float distance = hit.distance;
        StringBuilder sb = new();

        List<Interaction> options = new();
        
        foreach (var opt in interactions)
        {
            if (!opt.canInteract || opt.action == null)
            {
                continue;
            }

            float range = float.IsNaN(opt.range) ? defaultRange : opt.range;

            if (distance > range)
            {
                continue;
            }

            options.Add(opt);

            string binding = GetBindingString(opt.action.action);
            string prompt = opt.prompt;

            sb.AppendLine(prompt.Replace("{key}", $"[{binding}]"));
        }

        if (interactText != null)
        {
            if (options.Count > 0)
            {
                interactText.text = sb.ToString().TrimEnd('\n', '\r');
            }
            else
            {
                interactText.text = string.Empty;
            }
        }

        foreach (var option in options)
        {
            InputAction action = option.action.action;
            if (option.isContinuous)
            {
                if (action.ReadValue<float>() > 0f)
                {
                    option.Invoke();
                    break;
                }
            }
            else
            {
                if (action.WasPressedThisFrame())
                {
                    option.Invoke();
                    break;
                }
            }
        }
    }

    private void ClearPrompt()
    {
        if (interactText != null)
        {
            interactText.text = string.Empty;
        }
    }

    private string GetBindingString(InputAction action)
    {
        string group = null;
        if (Gamepad.current != null)
        {
            group = "Gamepad";
        }
        /* else if (.. etc) */
        else if (Keyboard.current != null || Mouse.current != null)
        {
            group = "Keyboard";
        }

        string display = action.GetBindingDisplayString(group: group);
        if (string.IsNullOrEmpty(display))
        {
            display = action.GetBindingDisplayString();
        }

        return display;
    }
}
