using TMPro;
using UnityEngine;


/// <summary>
/// A simple example implementation of a UI console.
/// </summary>

public class ConsoleView : MonoBehaviour
{
    [SerializeField] private Console console;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text output;
    [SerializeField] private TMP_InputField input;

    [SerializeField] private int visibleLines = 25;
    [SerializeField] private bool newestFirst = false;
    [SerializeField] private bool showStackTrace = false;

    // Subscribes to:
        // console.Opened -> activates panel, ActivateInputField, render
        // console.Closed -> deactivate panel
        // console.BufferChanged -> render
        // input.onSubmit -> console.Execute(input.text), clear, refocus

    private void Render()
    {
        // get last n=visibleLines entries from buffer
        // format each as "[HH:mm:ss] <message>"
            // append (x{count}) if entry.count > 1
            // prepend * if entry.unseen
            // if showStackTrace and entry.type is Error or Exception,
                // append stack trace on new line
        // use reverse order if newestFirst
        // assign/update/join
    }
}
