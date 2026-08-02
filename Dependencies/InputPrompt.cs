using UnityEngine.InputSystem;


public interface IInputPromptFormatter
{
    string Format(string prompt, InputActionReference action);
}

/// <summary>
/// Shared abstraction class for managing input prompt styling to integrate with an external system.
/// </summary>
public static class InputPrompt
{
    private static IInputPromptFormatter formatter = Fallback.Instance;
    public static IInputPromptFormatter Formatter
    {
        get => formatter;
        set => formatter = value ?? Fallback.Instance;
    }

    /// <summary>
    /// If no input glyph system is used, replaces {key} with [BindingDisplayString] in prompt text.
    /// </summary>
    private class Fallback : IInputPromptFormatter
    {
        public static readonly Fallback Instance = new();
        
        public string Format(string prompt, InputActionReference action)
        {
            if (string.IsNullOrEmpty(prompt) || action == null)
            {
                return prompt;
            }

            if (prompt.Contains("{key}"))
            {
                string binding = GetBindingDisplayString(action.action);
                return prompt.Replace("{key}", $"[{binding}]");                
            }

            return prompt;
        }

        /// <summary>
        /// Gets the binding display string (e.g. LMB for Mouse LeftClick) associated with an InputAction.
        /// </summary><remarks>
        /// If a gamepad is connected, its string will be used. Otherwise displays keyboard/mouse.</remarks>
        private static string GetBindingDisplayString(InputAction action)
        {
            string group = null;
            if (Gamepad.current != null)
            {
                group = "Gamepad";
            }
            /* else if (XR ..) */
            else if (Keyboard.current != null
                || Mouse.current != null)
            {
                group = "Keyboard";
            }

            string display = action.GetBindingDisplayString(group: group);
            return string.IsNullOrEmpty(display) 
                ? action.GetBindingDisplayString() 
                : display;
        }
    }
}
