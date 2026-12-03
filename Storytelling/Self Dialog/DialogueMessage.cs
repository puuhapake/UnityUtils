/// <summary>
/// Struct containing a speaker tag and message contents.
/// </summary>
[System.Serializable]
public struct DialogueMessage
{
    public string speaker;
    [UnityEngine.TextArea(3, 7)] public string message;
}