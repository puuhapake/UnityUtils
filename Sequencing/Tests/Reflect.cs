using System;
using System.Reflection;

internal static class Reflect
{
    public static T GetField<T>(object obj, string name) 
        => (T)FindField(obj, name).GetValue(obj);
    
    public static void SetField(object obj, string name, object value) 
        => FindField(obj, name).SetValue(obj, value);

    public static object InvokePrivate(object obj, string name, params object[] args)
    {
        var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        var method = obj.GetType().GetMethod(name, flags)
            ?? throw new InvalidOperationException($"Method '{name}' not found on {obj.GetType().Name}");

        return method.Invoke(obj, args);
    }

    private static FieldInfo FindField(object obj, string name)
    {
        var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly;

        var field = obj.GetType().GetField(name, flags)
            ?? throw new InvalidOperationException($"Field '{name}' not found on {obj.GetType().Name}");

        return field;
    }
}