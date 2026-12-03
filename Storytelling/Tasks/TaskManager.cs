using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine;
using TMPro;

/// <summary>
/// Manages task groups and events. v1.2
/// </summary>
public class TaskManager : MonoBehaviour
{
    [System.Serializable]
    public class TaskGroupEvent
    {
        public TaskGroup group;
        public UnityEvent onGroupCompleted;
    }

    [SerializeField] private TaskGroup[] groups;
    [SerializeField] private List<TaskGroupEvent> taskGroupCompleteEvents = new();
    [SerializeField] private TMP_Text taskText;

    public static TaskManager Instance { get; private set; }
    public int CurrentGroupIndex { get; private set; } = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        foreach (var group in groups)
        {
            group.ResetGroup();
        }

        NextGroup();
    }

    /// <summary>
    /// Complete a given task and update task list.
    /// </summary>
    public void CompleteTask(Task task)
    {
        if (CurrentGroupIndex < 0 || CurrentGroupIndex >= groups.Length)
        {
            return;
        }

        if (!groups[CurrentGroupIndex].Contains(task))
        {
            Debug.LogWarning($"Task {task.name} is inactive, omitting...");
            return;
        }

        Log.Message($"Completed task on {task.name}: {task.Objective}");
        task.SetComplete();
        UpdateUI();

        if (CheckAllTasks())
        {
            var tg = groups[CurrentGroupIndex];
            tg.CompleteGroup();

            var ev = taskGroupCompleteEvents.Find(
                e => e.group == tg);
            ev?.onGroupCompleted.Invoke();

            NextGroup();
        }
    }

    /// <summary>
    /// Updates the user interface.
    /// </summary>
    public void UpdateUI()
    {
        if (taskText == null)
        {
            return;
        }

        if (CurrentGroupIndex < 0 || CurrentGroupIndex >= groups.Length)
        {
            taskText.text = "";
            return;
        }

        var sb = new System.Text.StringBuilder();
        var currentGroup = groups[CurrentGroupIndex];

        foreach (var task in currentGroup.Tasks)
        {
            if (task.IsComplete)
            {
                continue;
            }
            sb.AppendLine(task.Objective);
        }

        taskText.text = sb.ToString().Trim();
    }

    /// <summary>
    /// Checks completion status of all tasks.
    /// </summary>
    private bool CheckAllTasks()
    {
        var tasks = groups[CurrentGroupIndex].Tasks;
        foreach (var task in tasks)
        {
            if (!task.IsComplete) return false;
        }

        return true;
    }

    /// <summary>
    /// Proceeds to the next task group.
    /// </summary>
    private void NextGroup()
    {
        for (int i = CurrentGroupIndex + 1; i < groups.Length; i++)
        {
            if (!groups[i].IsComplete)
            {
                SetActiveGroup(i);
                return;
            }
        }

        Debug.Log("No more tasks found.");
        CurrentGroupIndex = -1;
        UpdateUI();
    }

    /// <summary>
    /// Sets the active task group.
    /// </summary>
    private void SetActiveGroup(int index)
    {
        CurrentGroupIndex = index;
        UpdateUI();
    }

    /// <summary>
    /// Changes the TaskText TextMeshPro object used.
    /// </summary>
    public void TaskText(TMP_Text taskText)
    {
        this.taskText = taskText;
    }
}
