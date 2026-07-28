using UnityEngine;
using UnityEngine.InputSystem;


/// <summary>
/// 
/// </summary>

public interface IInputPromptFormatter
{
    string Format(string prompt, InputActionReference action);
}

public static class InputPrompt
{
    private static IInputPromptFormatter formatter;
    public static IInputPromptFormatter Formatter
    {
        get => formatter;
        set => formatter = value;
    }

    private class Fallback : IInputPromptFormatter
    {
        public static readonly Fallback Instance = new();
        
        public string Format(string prompt, InputActionReference action)
        {
            if (string.IsNullOrEmpty(prompt) || action == null || !prompt.Contains("{key}"))
            {
                return prompt;
            }

            string binding = GetBindingDisplayString(action.action);
            return prompt.Replace("{key}", binding);
        }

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
