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

    private void OnEnable()
    {
        if (autoStart)
        {
            StartSequence();
        }
    }

    public void StartSequence() => StartCoroutine(InvokeEvents());
    private IEnumerator InvokeEvents()
    {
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
    }
}
