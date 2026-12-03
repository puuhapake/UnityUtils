using UnityEngine;
using UnityEngine.Events;

using System.Collections;


[RequireComponent(typeof(Collider), typeof(AudioSource))]
public class Door : MonoBehaviour
{
    [Header("Motion")]
    [SerializeField] private float moveTime = 1f;
    [SerializeField] private Vector3 closedRotation = Vector3.zero;
    [SerializeField] private Vector3 openRotation = new(0f, 90f, 0f);
    [SerializeField] private bool disableCollision = false;
    [SerializeField] private AnimationCurve motionCurve 
        = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("State")]
    [SerializeField] private bool isOpen = false;
    [SerializeField] private bool locked = false;

    [Header("Audio")]
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField] private AudioClip lockedSound;

    [Header("Events"), Space]
    public UnityEvent onOpened;
    public UnityEvent onClosed;
    public UnityEvent onInteractWithLocked;
    public UnityEvent onMoveCompleted;

    private bool moving;
    private AudioSource audioSource;
    private new Collider collider;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        collider = GetComponent<Collider>();
    }

    public void Open()
    {
        if (isOpen || moving)
        {
            return;
        }

        Move(true);
    }

    public void Close()
    {
        if (!isOpen || moving)
        {
            return;
        }

        Move(false);
    }

    public void Toggle()
    {
        if (moving)
        {
            return;
        }

        if (isOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    public void Locked(bool locked) => this.locked = locked;

    public void SetOpenState(bool open)
    {
        if (open == isOpen)
        {
            return;
        }

        if (open)
        {
            Open();
        }
        else
        {
            Close();
        }
    }

    public void TryInteract()
    {
        if (locked)
        {
            PlaySound(lockedSound);
            onInteractWithLocked?.Invoke();
            return;
        }

        Toggle();
    }

    private void Move(bool open)
    {
        if (moving)
        {
            return;
        }

        StartCoroutine(MoveDoor(open));
    }

    private IEnumerator MoveDoor(bool open)
    {
        moving = true;

        bool _col = collider.enabled;
        if (disableCollision)
        {
            collider.enabled = false;
        }

        PlaySound(open ? openSound : closeSound);

        Quaternion startRot = transform.localRotation;
        Quaternion targetRot = Quaternion.Euler(open ? openRotation : closedRotation);
        float t = 0f;

        while (t < moveTime)
        {
            t += Time.deltaTime;
            float curve = motionCurve.Evaluate(Mathf.Clamp01(t / moveTime));
            transform.localRotation = Quaternion.Slerp(startRot, targetRot, curve);
            yield return null;
        }

        transform.localRotation = targetRot;
        isOpen = open;

        if (disableCollision)
        {
            collider.enabled = _col;
        }

        moving = false;
        onMoveCompleted?.Invoke();

        if (isOpen)
        {
            onOpened?.Invoke();
        }
        else
        {
            onClosed?.Invoke();
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}