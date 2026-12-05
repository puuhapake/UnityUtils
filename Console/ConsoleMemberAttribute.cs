using System;


[AttributeUsage(AttributeTargets.Field)]
public sealed class ConsoleMemberAttribute : Attribute
{
    public string Name { get; }

    public ConsoleMemberAttribute(string name = null)
    {
        
    }
}
