using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

using UnityEngine;


public static class MemberReflection
{
    private static readonly Dictionary<Type, Dictionary<string, FieldInfo>> MEMBER_CACHE = new();
    private static readonly Dictionary<Type, Dictionary<string, MethodInfo>> COMMAND_CACHE = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCaches()
    {
        MEMBER_CACHE.Clear();
        COMMAND_CACHE.Clear();
    }

    public static bool TryResolveMember(
        GameObject target, string memberName, out MemberAccessor accessor, out string error)
    {
        if (memberName == "active")
        {
            accessor = new MemberAccessor("active", typeof(bool),
                () => target.activeSelf,
                v => target.SetActive((bool)v));
            error = null;
            return true;
        }

        if (memberName == "position")
        {
            accessor = new MemberAccessor("position", typeof(Vector3),
                () => target.transform.position,
                v => target.transform.position = (Vector3)v);
            error = null;
            return true;
        }

        var matches = new List<(ConsoleAccessible Owner, FieldInfo Field)>();
        foreach (ConsoleAccessible component in target.GetComponents<ConsoleAccessible>())
        {
            var map = GetMemberMap(component.GetType());
            if (map.TryGetValue(memberName, out FieldInfo field))
            {
                matches.Add((component, field));
            }
        }

        if (matches.Count == 0)
        {
            accessor = null;
            error = $"No member '{memberName}' on target.";
            return false;
        }

        if (matches.Count > 1)
        {
            string owners = string.Join(", ", matches.Select(m => m.Owner.GetType().Name));
            accessor = null;
            error = $"Member '{memberName}' is declared on multiple components: {owners}.";
            return false;
        }

        var (owner, resolvedField) = matches[0];
        accessor = new MemberAccessor(
            memberName,
            resolvedField.FieldType,
            () => resolvedField.GetValue(owner),
            v => resolvedField.SetValue(owner, v));
        error = null;
        return true;
    }

    public static IReadOnlyList<MemberDescriptor> EnumerateMembers(GameObject target)
    {
        // built-ins first, then per-provider fields tagged with owning type
        throw new NotImplementedException();
    }

    public static IReadOnlyDictionary<string, MethodInfo> GetCommandMap(Type type)
    {
        if (!COMMAND_CACHE.TryGetValue(type, out var map))
        {
            map = BuildCommandMap(type);
            COMMAND_CACHE[type] = map;
        }
        return map;
    }

    private static Dictionary<string, FieldInfo> GetMemberMap(Type type)
    {
        if (!MEMBER_CACHE.TryGetValue(type, out var map))
        {
            map = BuildMemberMap(type);
            MEMBER_CACHE[type] = map;
        }
        return map;
    }

    private static Dictionary<string, FieldInfo> BuildMemberMap(Type type) { throw new NotImplementedException(); }
    private static Dictionary<string, MethodInfo> BuildCommandMap(Type type) { throw new NotImplementedException(); }
}

public sealed class MemberAccessor
{
    public string Name { get; }
    public Type Type { get; }
    public Func<object> Get { get; }
    public Action<object> Set { get; }

    public MemberAccessor(string name, Type type, Func<object> get, Action<object> set)
    {
        Name = name;
        Type = type;
        Get = get;
        Set = set;
    }
}
