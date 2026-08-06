using UnityEngine;
using UnityEngine.Events;


public class AccumulatorEvent : MonoBehaviour
{
    [SerializeField] private float targetValue = 1f;
    [SerializeField] private bool useUnscaledTime = false;
    [SerializeField] private float decayRate = 0f;

    [Space]
    public UnityEvent onCompleted;
    public UnityEvent<float> onValueChanged;

    private float value = 0f;
    private bool active = false;

    public float Value => value;
    public float Progress => targetValue > 0f
        ? value / targetValue
        : 0f;

    public void TargetValue(float value) => targetValue = Mathf.Max(0f, value);
    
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
            onValueChanged?.Invoke(Progress);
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
            onValueChanged?.Invoke(Progress);
        }

        if (value >= targetValue)
        {
            onCompleted?.Invoke();
        }
    }
}
