using UnityEngine;


[CreateAssetMenu(menuName = "TWiener/Audio Source")]
public class AudioSourceTWiener : TWiener
{
    public float targetVolume = 1f;

    public override void Play(GameObject obj)
    {
        if (!obj.TryGetComponent(out AudioSource src))
        {
            Debug.LogWarning($"AudioSource TWiener {obj.name} has no AudioSource component.");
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
