using UnityEngine;
using UnityEngine.Events;


public abstract class TWiener : ScriptableObject
{
    public float duration = 1f;
    public AnimationCurve curve = AnimationCurve.Linear(0, 0, 1, 1);
    
    public UnityEvent onComplete;

    public abstract void Play(GameObject obj);
}