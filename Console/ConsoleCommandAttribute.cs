using System;


[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ConsoleCommandAttribute : Attribute
{
    public string Name { get; }
    public string Description { get; }
    public string Usage { get; }
    public string[] Aliases { get; }

    public ConsoleCommandAttribute(string name,
        string description = "",
        string usage = "",
        params string[] aliases)
    {

    }
}
