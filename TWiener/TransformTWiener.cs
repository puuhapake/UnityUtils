using UnityEngine;


public enum TransformTweenType { Position, Rotation, Scale, All }
public enum TransformSpace { Local, World }
public enum ValueMode { Absolute, Relative }

[CreateAssetMenu(menuName = "TWiener/Transform")]
public class TransformTWiener : TWiener
{
    public Vector3 positionValue = Vector3.zero;
    public Vector3 rotationValue = Vector3.zero;
    public Vector3 scaleValue = Vector3.one;

    public TransformTweenType tweenType = TransformTweenType.Position;
    public TransformSpace space = TransformSpace.Local;
    public ValueMode mode = ValueMode.Absolute;

    public override void Play(GameObject obj)
    {
        Transform tf = obj.transform;

        bool all = tweenType is TransformTweenType.All;
        bool pos = all || tweenType is TransformTweenType.Position;
        bool rot = all || tweenType is TransformTweenType.Rotation;
        bool scale = all || tweenType is TransformTweenType.Scale;

        Vector3 targetPosition = positionValue;
        Vector3 targetRotation = rotationValue;
        Vector3 targetScale = scaleValue;

        Vector3 startScale = tf.localScale;
        Vector3 startPosition;
        Vector3 startRotation;
        if (space is TransformSpace.Local)
        {
            startPosition = tf.localPosition;
            startRotation = tf.localEulerAngles;
        }
        else
        {
            startPosition = tf.position;
            startRotation = tf.eulerAngles;
        }

        if (mode is ValueMode.Relative)
        {
            if (pos)
            {
                targetPosition = startPosition + targetPosition;
            }
            if (rot)
            {
                targetRotation = startRotation + targetRotation;
            }
            if (scale)
            {
                targetScale = startScale + targetScale;
            }
        }

        int tweens = (pos ? 1 : 0) + (rot ? 1 : 0) + (scale ? 1 : 0);
        if (tweens == 0)
        {
            return;
        }

        int i = 0;
        System.Action onCompleteOne = () =>
        {
            i++;
            if (i >= tweens)
            {
                onComplete?.Invoke();
            }
        };

        if (pos)
        {
            TweenVector3(startPosition, targetPosition, duration, curve,
                v =>
                {
                    if (space == TransformSpace.Local)
                    {
                        tf.localPosition = v;
                    }
                    else
                    {
                        tf.position = v;
                    }
                },
                onCompleteOne
            );
        }

        if (rot)
        {
            Quaternion startQuaternion = space == TransformSpace.Local ? tf.localRotation : tf.rotation;
            Quaternion endQuaternion = Quaternion.Euler(targetRotation);

            TWienerManager.Instance.TweenFloat(
                setter: f =>
                {
                    Quaternion q = Quaternion.Slerp(startQuaternion, endQuaternion, f);
                    if (space is TransformSpace.Local)
                    {
                        tf.localRotation = q;
                    }
                    else
                    {
                        tf.rotation = q;
                    }
                },
                start: 0f,
                end: 1f,
                duration: duration,
                curve: curve,
                onComplete: () =>
                {
                    if (space is TransformSpace.Local)
                    {
                        tf.localRotation = endQuaternion;
                    }
                    else
                    {
                        tf.rotation = endQuaternion;
                    }
                    onCompleteOne();
                }
            );
        }

        if (scale)
        {
            TweenVector3(startScale, targetScale, duration, curve,
                v => tf.localScale = v, onCompleteOne);
        }
    }

    public static void TweenVector3(Vector3 start, Vector3 end, float duration, 
        AnimationCurve curve, System.Action<Vector3> apply, System.Action onDone)
    {
        TWienerManager.Instance.TweenFloat(
            setter: f => apply(Vector3.LerpUnclamped(start, end, f)),
            start: 0f,
            end: 1f,
            duration: duration,
            curve: curve,
            onComplete: () =>
            {
                apply(end);
                onDone();
            }
        );
    }
}
