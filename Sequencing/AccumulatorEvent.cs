using UnityEngine;
using UnityEngine.Events;


public class AccumulatorEvent : MonoBehaviour
{
    [SerializeField] private float targetValue = 1f;
    [SerializeField] private bool useUnscaledTime = false;
    [SerializeField] private float decayRate = 0f;

    [Space]
    public UnityEvent onCompleted;
    public UnityEvent<float> onProgressChanged;

    private float value = 0f;
    private bool active = false;
    private bool completed = false;

    public float Value => value;
    public bool IsComplete => completed;
    public float Progress => targetValue > 0f
        ? Mathf.Clamp01(value / targetValue)
        : 0f;

    public void TargetValue(float value)
    {
        targetValue = Mathf.Max(0f, value);

        if (this.value < targetValue)
        {
            completed = false;
        }
    }

    public void ResetValue()
    {
        value = 0f;
        active = false;
        completed = false;
        onProgressChanged?.Invoke(Progress);
    }

    private void Update()
    {
        if (active)
        {
            active = false;
            return;
        }

        float delta = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

        if (decayRate > 0f && value > 0f)
        {
            value -= delta * decayRate;
            value = Mathf.Max(0f, value);
            onProgressChanged?.Invoke(Progress);
        }
    }

    public void Accumulate()
    {
        active = true;
        float delta = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        
        if (value < targetValue)
        {
            value += delta;
            if (value > targetValue)
            {
                value = targetValue;
            }

            onProgressChanged?.Invoke(Progress);
        }

        if (!completed && value >= targetValue)
        {
            Log.Message(this, $"Finished accumulating.");
            
            completed = true;
            onCompleted?.Invoke();
        }
    }
}
