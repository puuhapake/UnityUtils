using Graphic = UnityEngine.UI.Graphic;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine;
using TMPro;

/*
A dialogue system that manages on-screen UI text dialogues.
Messages are displayed with a typewriter effect, one character at a time, with a given speed.
Player movement is disabled by default while dialogue plays. 

Usage:  * Attach the DialogueEvent.cs component to a GameObject.
    * Define messages in the Inspector.
        Then, call DialogueEvent.TriggerDialogue().
    * Alternatively, define messages elsewhere,        
        and call Instance.StartDialogue(messages).
    * Finally, it's possible to display a single message that cannot proceed to others
        by calling DialogueManager.ShowSingle(string message, string speaker).
*/

/// <summary>
/// Manages a UI text box with a collection of dialogue lines displayed with a typewriter effect.
/// </summary>
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [SerializeField] private TMP_Text speaker;
    [SerializeField] private TMP_Text message;
    [SerializeField] private GameObject panel;
    [SerializeField] private float speed = 14f;
    [SerializeField] private float fadeDuration = 0.8f;
    [SerializeField] private InputActionReference progress;
    [SerializeField] private PlayerController player;
    [SerializeField] private Interactor interactor;

    private Queue<DialogueMessage> messages = new();
    private Dictionary<Graphic, float> alphas = new();
    private Coroutine type;
    private Coroutine fade;
    private DialogueMessage current;
    private bool isActive;

    [HideInInspector] public UnityEvent OnDialogueCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

        panel.SetActive(false);
        CacheAlpha();
    }

    private void OnEnable()
    {
        progress.action.Enable();
        progress.action.performed += OnProgress;
    }

    private void OnDisable()
    {
        progress.action.Disable();
        progress.action.performed -= OnProgress;
        if (type != null) StopCoroutine(type);           
        if (fade != null) StopCoroutine(fade);           
    }

    /// <summary>
    /// Get and save default graphic alpha values.
    /// </summary>
    private void CacheAlpha()
    {
        alphas.Clear();
        foreach (var g in panel.GetComponentsInChildren<Graphic>(true))
            alphas[g] = g.color.a;
    }

    /// <summary>
    /// Disable raycast interactions and player movements.
    /// </summary>
    private void FreezePlayer(bool status = true)
    {
        //player.canControl = !status;
        interactor.enabled = !status;
    }

    /// <summary>
    /// Enqueues a list of messages and displays them on the UI.
    /// </summary>
    public void StartDialogue(List<DialogueMessage> msgs)
    {
        messages.Clear();
        FreezePlayer();

        ResetGraphics();
        panel.SetActive(true);

        message.text = "";
        message.maxVisibleCharacters = 0;
        message.ForceMeshUpdate();

        foreach (var msg in msgs)
        {
            messages.Enqueue(msg);
        }

        if (fade != null)
        {
            StopCoroutine(fade);
            ResetGraphics();
        }

        isActive = true;
        NextMessage();
    }

    /// <summary>
    /// Progresses to the next message in the queue.
    /// </summary>
    private void NextMessage()
    {
        if (messages.Count == 0)
        {
            fade = StartCoroutine(Fade());
            return;
        }

        current = messages.Dequeue();
        speaker.text = string.IsNullOrEmpty(current.speaker) ? "Jag" : current.speaker;

        if (type != null) StopCoroutine(type);
        message.text = current.message;
        message.maxVisibleCharacters = 0;
        message.ForceMeshUpdate();
        type = StartCoroutine(Type());
    }

    /// <summary>
    /// Enqueues a single message on the dialogue UI before disposing it.
    /// </summary>
    public void ShowSingle(string message, string speaker = "")
    {
        DialogueMessage single = new DialogueMessage
        {
            speaker = speaker,
            message = message
        };
        StartDialogue(new List<DialogueMessage> { single });
    }

    private IEnumerator Type()
    {
        message.text = "";
        message.ForceMeshUpdate();

        string full = current.message;
        TMP_TextInfo info = message.GetTextInfo(full);
        message.maxVisibleCharacters = 0;

        message.textWrappingMode = TextWrappingModes.Normal;
        message.overflowMode = TextOverflowModes.Truncate;

        int totalVisible = info.characterCount;
        int currentVisible = 0;

        while (currentVisible < totalVisible)
        {
            while (currentVisible < totalVisible && ShouldSkip(full, currentVisible))
                currentVisible++;

            if (currentVisible >= totalVisible)
                break;

            message.maxVisibleCharacters = ++currentVisible;
            yield return new WaitForSeconds(1 / Mathf.Abs(speed) + Mathf.Epsilon);
        }

        message.maxVisibleCharacters = totalVisible;
        type = null;
    }

    private bool ShouldSkip(string text, int i)
    {
        if (text[i] == '<')
        {
            for (int x = i + 1; x < Mathf.Min(i + 10, text.Length); x = i++)
            {
                char c = text[i];
                if (c == '>')
                    return true;
                if (char.IsWhiteSpace(c) || c == '=')
                    continue;
                if (!char.IsLetter(c) && c != '/')
                    break;
            }
        }
        return false;
    }

    /*
    /// <summary>
    /// Typewriter effect coroutine.
    /// </summary>
    private IEnumerator Type()
    {
        message.text = "";
        foreach (char c in current.message)
        {
            message.text += c;
            yield return new WaitForSeconds(1 / Mathf.Abs(speed) + Mathf.Epsilon);
        }
        type = null;
    }
    */

    /// <summary>
    /// Callback event for progressing the dialogue.
    /// </summary>
    private void OnProgress(InputAction.CallbackContext context)
    {
        if (!isActive) return;

        if (type != null)
        {
            StopCoroutine(type);
            message.maxVisibleCharacters = message.textInfo.characterCount;
//            message.text = current.message;
            type = null;
        }
        else
        {
            NextMessage();
        }
    }

    /// <summary>
    /// Fade UI coroutine.
    /// </summary>
    private IEnumerator Fade()
    {
        List<Graphic> graphics = new(panel.GetComponentsInChildren<Graphic>());
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            foreach (var g in graphics)
            {
                if (!alphas.TryGetValue(g, out float orig))
                    break;

                Color c = g.color;
                c.a = Mathf.Lerp(orig, 0, elapsed / fadeDuration);
                g.color = c;
            }
            yield return null;
        }

        panel.SetActive(false);
        isActive = false;
        FreezePlayer(false);

        OnDialogueCompleted?.Invoke();
    }

    /// <summary>
    /// Resets graphic alphas to cached values.
    /// </summary>
    private void ResetGraphics()
    {
        foreach (var g in alphas)
        {
            if (g.Key == null)
                continue;

            Color c = g.Key.color;
            c.a = g.Value;
            g.Key.color = c;
        }
    }
}
