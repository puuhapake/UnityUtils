using UnityEngine;


[CreateAssetMenu(menuName = "TWiener/Audio Source")]
public class AudioSourceTWiener : TWiener
{
    public float targetVolume = 1f;

    public override void Play(GameObject obj)
    {
        if (!obj.TryGetComponent(out AudioSource src))
        {
            Log.Warn(this, $"{obj.name} is missing an AudioSource component.");
            return;
        }

        float start = src.volume;
        TWienerManager.Instance.TweenFloat(
            setter: f => src.volume = f,
            start: start,
            end: targetVolume,
            duration: duration,
            curve: curve,
            onComplete: () =>
            {
                src.volume = targetVolume;
                onComplete?.Invoke();
            }
        );
    }
}
