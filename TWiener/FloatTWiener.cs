using UnityEngine;

using System;
using System.Collections.Generic;
using System.Reflection;


[CreateAssetMenu(menuName = "TWiener/Float")]
public class FloatTWiener : TWiener
{
    public string component;
    public string property;

    public float endValue = 1f;
    public bool isRelative = false;

    private static readonly Dictionary<string, (
        Func<object, float> getter, Action<object, float> setter
        )> cache = new();

    public override void Play(GameObject obj)
    {
        if (obj == null)
        {
            return;
        }

        string key = $"{component}|{property}";
        if (!cache.TryGetValue(key, out var accessors))
        {
            Component c = obj.GetComponent(component);
            if (c == null)
            {
                return;
            }

            Type type = c.GetType();
            BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
            
            PropertyInfo p = type.GetProperty(property, flags);
            FieldInfo f = type.GetField(property, flags);

            if (p != null && p.PropertyType == typeof(float))
            {
                if (!p.CanRead || !p.CanWrite)
                {
                    return;
                }

                accessors.getter = (_ref) => (float)p.GetValue(_ref);
                accessors.setter = (_ref, val) => p.SetValue(_ref, val);
            }
            else if (f != null && f.FieldType == typeof(float))
            {
                accessors.getter = (_ref) => (float)f.GetValue(_ref);
                accessors.setter = (_ref, val) => f.SetValue(_ref, val);
            }
            else
            {
                return;
            }
            cache[key] = accessors;
        }

        Component target = obj.GetComponent(component);
        if (target == null)
        {
            return;
        }

        float start = accessors.getter(target);
        float end = isRelative ? start + endValue : endValue;

        TWienerManager.Instance.TweenFloat(
            setter: f => accessors.setter(target, f),
            start: start,
            end: end,
            duration: duration,
            curve: curve,
            onComplete: () =>
            {
                accessors.setter(target, end);
                onComplete?.Invoke();
            }
        );
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ClearCache()
    {
        cache.Clear();
    }
}
