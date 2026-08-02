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
    [SerializeField] private InputActionReference defaultInputAction = default;

    private readonly StringBuilder sb = new();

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

        var allOptions = interactable.Interactions();
        if (allOptions == null || allOptions.Count == 0)
        {
            ClearPrompt();
            return;
        }

        float distance = hit.distance;
        bool validOptionExists = false;

        sb.Clear();

        foreach (var option in allOptions)
        {
            if (!IsValidOption(option, distance, out var action))
            {
                continue;
            }

            validOptionExists = true;
            sb.AppendLine(InputPrompt.Formatter.Format(option.Prompt(), action));
        }

        if (!validOptionExists)
        {
            if (interactText != null)
            {
                interactText.text = string.Empty;
            }
            return;
        }

        if (interactText != null)
        {
            interactText.text = sb.ToString().TrimEnd('\n', '\r');
        }

        foreach (var option in allOptions)
        {
            if (!IsValidOption(option, distance, out var _action))
            {
                continue;
            }

            InputAction action = _action.action;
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

    private bool IsValidOption(Interaction option, float distance, out InputActionReference action)
    {
        action = null;

        if (!option.canInteract)
        {
            return false;
        }

        float range = defaultRange;
        if (option.overrideRange && option.range > 0f)
        {
            range = option.range;
        }

        if (distance > range)
        {
            return false;
        }

        action = option.action ?? defaultInputAction;
        return action != null;
    }
}
