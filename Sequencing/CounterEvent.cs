using UnityEngine;
using UnityEngine.Events;


/// <summary>
/// 
/// </summary>

public class CounterEvent : MonoBehaviour
{
    [SerializeField] private int targetValue = 2;
    public UnityEvent onCompleted;

    private int value = 0;
    private bool completed = false;

    public int Value => value;
    
    public void IsComplete(bool complete)
    {
        completed = complete;
    }

    public void TargetValue(int value) => targetValue = value;

    public void Increment() => UpdateValue(1);
    public void Decrement() => UpdateValue(-1);

    public void ResetValue()
    {
        value = 0;
        completed = false;
    }

    public void Add(int value) => UpdateValue(value);
    public void Subtract(int value) => UpdateValue(-value);

    private void UpdateValue(int delta)
    {
        value += delta;

        if (completed)
        {
            return;
        }

        if (value >= targetValue)
        {
            completed = true;
            onCompleted?.Invoke();
        }
    }
}
