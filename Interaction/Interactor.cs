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
    private Focusable prevFocus;

    private void Update()
    {
        if (!Physics.Raycast(transform.position, transform.forward,
            out RaycastHit hit, maximumRange, ~ignoreRaycast))
        {
            ClearPrompt();
            ClearFocus();
            return;
        }

        float distance = hit.distance;
        UpdateFocus(hit, distance);

        if (!hit.collider.TryGetComponent(out IInteractable interactable) 
            || !interactable.CanInteract)
        {
            ClearPrompt();
            ClearFocus();
            return;
        }

        var allOptions = interactable.Interactions();
        if (allOptions == null || allOptions.Count == 0)
        {
            ClearPrompt();
            return;
        }

        sb.Clear();
        bool validOptionExists = false;

        foreach (var option in allOptions)
        {
            if (!GetOptionState(option, distance, out var action, out var prompt, out _))
            {
                continue;
            }

            validOptionExists = true;
            sb.AppendLine(InputPrompt.Formatter.Format(option.Prompt(), action));
        }

        if (!validOptionExists)
        {
            ClearPrompt();
            return;
        }

        if (interactText != null)
        {
            interactText.text = sb.ToString().TrimEnd('\n', '\r');
        }

        foreach (var option in allOptions)
        {
            if (!GetOptionState(option, distance, out var _action, out _, out var fail))
            {
                continue;
            }

            InputAction action = _action.action;
            if (option.isContinuous)
            {
                if (action.ReadValue<float>() > 0f)
                {
                    if (fail)
                    {
                        option.onInteractFailed?.Invoke();
                    }
                    else
                    {
                        option.Invoke();
                    }
                    break;
                }
            }
            else
            {
                if (action.WasPressedThisFrame())
                {
                    if (fail)
                    {
                        option.onInteractFailed?.Invoke();
                    }
                    else
                    {
                        option.Invoke();
                    }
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

    private void ClearFocus()
    {
        if (prevFocus != null)
        {
            prevFocus.onFocusExit?.Invoke();
            prevFocus = null;
        }
    }

    private void UpdateFocus(RaycastHit hit, float distance)
    {
        if (hit.collider.TryGetComponent(out Focusable focusable))
        {
            float range = focusable.overrideRange && focusable.range > 0f ? focusable.range : defaultRange;

            if (distance <= range && distance <= maximumRange)
            {
                if (focusable != prevFocus)
                {
                    if (prevFocus != null)
                    {
                        prevFocus.onFocusExit?.Invoke();
                    }

                    focusable.onFocusEnter?.Invoke();
                    prevFocus = focusable;
                }
                return;
            }
        }

        ClearFocus();
    }

    private bool GetOptionState(Interaction option, float distance, 
        out InputActionReference action, out string prompt, out bool failed)
    {
        action = null;
        prompt = string.Empty;
        failed = false;

        if (option.events == null || option.events.Count == 0)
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

        if (!option.canInteract)
        {
            if (string.IsNullOrEmpty(option.failPrompt))
            {
                return false;
            }
            prompt = option.failPrompt;
            failed = true;
        }
        else
        {
            prompt = option.Prompt();
            if (string.IsNullOrEmpty(prompt))
            {
                return false;
            }
        }

        action = option.action != null ? option.action : defaultInputAction;
        return action != null;
    }
}
