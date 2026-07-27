using UnityEngine;

using System.Collections.Generic;
using System;


/// <summary>
/// 
/// </summary>

public class TWienerManager : MonoBehaviour
{
    private static TWienerManager instance;
    public static TWienerManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new("TWiener Manager");
                instance = go.AddComponent<TWienerManager>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    private struct TweenTask
    {
        public Action<float> setter;
        public Action onComplete;
        
        public float start;
        public float end;

        public float duration;
        public float elapsed;

        public AnimationCurve curve;
        public bool isActive;
    }

    private readonly List<TweenTask> tasks = new();
    private readonly List<int> completedIndices = new();

    private void Update()
    {
        completedIndices.Clear();

        for (int i = 0; i < tasks.Count; i++)
        {
            TweenTask task = tasks[i];

            if (!task.isActive)
            {
                continue;
            }

            task.elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(task.elapsed / task.duration);
            float ev = task.curve.Evaluate(t);

            float current = Mathf.LerpUnclamped(task.start, task.end, ev);

            task.setter?.Invoke(current);

            if (t >= 1f)
            {
                task.setter?.Invoke(task.end);
                task.isActive = false;
                task.onComplete?.Invoke();
                completedIndices.Add(i);
            }

            tasks[i] = task;
        }

        for (int i = completedIndices.Count - 1; i >= 0; i--)
        {
            tasks.RemoveAt(completedIndices[i]);
        }
    }

    public void TweenFloat(Action<float> setter, float start, float end, float duration, 
        AnimationCurve curve, Action onComplete = null)
    {
        tasks.Add(new TweenTask
        {
           setter = setter,
           onComplete = onComplete,
           start = start,
           end = end,
           duration = duration,
           elapsed = 0f,
           curve = curve ?? AnimationCurve.Linear(0, 0, 1, 1),
           isActive = true
        });
    }
}