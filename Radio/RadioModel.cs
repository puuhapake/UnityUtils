using UnityEngine;


/// <summary>
/// 
/// </summary>

public class RadioModel : MonoBehaviour
{
    [SerializeField] private Transform needle, knob;
    [SerializeField] private InteractiveRadio radio;
    [SerializeField] private Vector2 knobRange = new(5f, 270f);
    [SerializeField] private Vector2 needleRange = new(0.65f, -0.5f);

    private void LateUpdate()
    {
        if (radio == null)
        {
            return;
        }

        UpdateNeedle(radio.Frequency);
        UpdateKnob(radio.MasterVolume);
    }

    private void UpdateNeedle(float frequency)
    {
        float f = Mathf.InverseLerp(radio.MinFrequency, radio.MaxFrequency, frequency);
        float pos = Mathf.Lerp(needleRange.x, needleRange.y, f);

        Vector3 localPos = needle.localPosition;
        localPos.x = pos;
        needle.localPosition = localPos;
    }

    private void UpdateKnob(float volume)
    {
        float v = Mathf.Clamp01(volume);
        float angle = Mathf.Lerp(knobRange.x, knobRange.y, v);

        knob.localRotation = Quaternion.Euler(angle, -90f, 90f);
    }
}
