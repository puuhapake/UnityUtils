using UnityEngine;
using UnityEngine.Events;

using System.Collections;
using System;


public class EventSequencer : MonoBehaviour
{
    [Serializable]
    public class DelayedEvent
    {
        public string name = default;
        [Tooltip("Delay since previous event")] 
        public float delay = 0f;
        [Tooltip("Delay in unscaled real time?")]
        public bool realTime = false;
        [Space]
        public UnityEvent onInvoke;
    }

    [SerializeField] private DelayedEvent[] events;
    [SerializeField] private bool autoStart;

    private Coroutine sequence;

    private void OnEnable()
    {
        if (autoStart)
        {
            StartSequence();
        }
    }

    private void OnDisable()
    {
        StopSequence();
    }

    public void StartUnlessActive()
    {
        if (sequence != null)
        {
            return;
        }

        StartSequence();
    }

    public void StartSequence()
    {
        StopSequence();
        sequence = StartCoroutine(InvokeEvents());
    }

    public void StopSequence()
    {
        if (sequence == null)
        {
            Log.Message(this, $"Sequence already active");
            return;
        }

        StopCoroutine(sequence);
        sequence = null;
    }

    private IEnumerator InvokeEvents()
    {
        if (events == null)
        {
            Log.Warn(this, $"No events defined.", Log.Level.Critical);

            sequence = null;
            yield break;
        }

        foreach (var ev in events)
        {
            if (ev.realTime)
            {
                yield return new WaitForSecondsRealtime(ev.delay);
            }
            else
            {
                yield return new WaitForSeconds(ev.delay);
            }

            ev.onInvoke?.Invoke();
        }

        sequence = null;
    }
}
