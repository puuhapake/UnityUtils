using UnityEngine;


[CreateAssetMenu(menuName = "TWiener/Canvas Group")]
public class CanvasGroupTWiener : TWiener
{
    public float targetAlpha = 1f;

    public override void Play(GameObject obj)
    {
        if (!obj.TryGetComponent(out CanvasGroup group))
        {
            Log.Warn(this, $"{obj.name} Missing CanvasGroup component.");
            return;
        }

        float start = group.alpha;
        TWienerManager.Instance.TweenFloat(
            setter: f => group.alpha = f,
            start: start,
            end: targetAlpha,
            duration: duration,
            curve: curve,
            onComplete: () =>
            {
                group.alpha = targetAlpha;
                onComplete?.Invoke();
            }
        );
    }
}