using UnityEngine;
using UnityEngine.Events;


/// <summary>
/// 
/// </summary>

public class RandomEvent : MonoBehaviour
{
    [System.Serializable]
    struct WeightedEvent
    {
        public string name;
        public float weight;
        public UnityEvent onInvoke;
    }

    [SerializeField] private WeightedEvent[] events;

    public void InvokeRandom()
    {
        if (events == null || events.Length == 0)
        {
            return;
        }

        float total = 0f;
        foreach (var ev in events)
        {
            total += ev.weight;
        }

        if (total <= 0f)
        {
            return;
        }

        float rand = Random.Range(0f, total);
        float r = 0f;

        foreach (var ev in events)
        {
            r += ev.weight;
            if (rand <= r)
            {
                ev.onInvoke?.Invoke();
                return;
            }
        }

        Debug.LogError($"RandomEvent.cs {name} failed to select any event.");
    }
}
