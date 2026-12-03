using UnityEngine;

/// <summary>
/// A collection of grouped tasks.
/// </summary>
[CreateAssetMenu(menuName = "Task System/TaskGroup")]
public class TaskGroup : ScriptableObject
{
    [SerializeField] private Task[] tasks;

    public Task[] Tasks { get { return tasks; } }
    public bool IsComplete { get; private set; }

    /// <summary>
    /// Resets the completion status of a group.
    /// </summary>
    public void ResetGroup()
    {
        IsComplete = false;
        foreach (var task in Tasks)
        {
            task.SetComplete(false);
        }
    }

    /// <summary>
    /// Sets completion of all tasks in a group.
    /// </summary>
    public void CompleteGroup(bool complete = true)
    {
        IsComplete = complete;
        foreach (var task in Tasks)
        {
            task.SetComplete(complete);
        }
    }

    /// <summary>
    /// Returns whether given task exists in a group.
    /// </summary>
    public bool Contains(Task task)
    {
        foreach (var t in Tasks)
        {
            if (t == task)
            {
                return true;
            }
        }
        return false;
    }
}
