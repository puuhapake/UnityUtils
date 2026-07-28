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
        StringBuilder sb = new();

        List<Interaction> options = new();
        
        foreach (var option in allOptions)
        {
            if (!option.canInteract || option.action == null)
            {
                continue;
            }

            float range = float.IsNaN(option.range) || option.range <= 0 ? defaultRange : option.range;

            if (distance > range)
            {
                continue;
            }

            options.Add(option);
            sb.AppendLine(InputPrompt.Formatter.Format(option.prompt, option.action));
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
}
