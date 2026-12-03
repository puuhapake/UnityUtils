using UnityEngine;

/// <summary>
/// Tracks objective completion and sets task text.
/// </summary>
[CreateAssetMenu(menuName = "Task System/Task")]
public class Task : ScriptableObject
{
    [SerializeField] private string objective;

    public string Objective { get { return objective; } }
    public bool IsComplete { get; private set; }

    public void SetComplete(bool set = true) => IsComplete = set;
}
