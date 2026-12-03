using NUnit.Framework;
using System.Collections.Generic;
using BindingFlags = System.Reflection.BindingFlags;

using UnityEngine;
using UnityEngine.Events;
using TMPro;


public class TaskManagerTests
{
    private TaskManager manager;

    private Task taskA;
    private Task taskB;
    private Task extraTask;

    private TaskGroup group0;
    private TaskGroup group1;

    private readonly BindingFlags flags
        = BindingFlags.NonPublic | BindingFlags.Instance;

    [SetUp]
    public void SetUp()
    {
        ResetInstance();

        taskA = ScriptableObject.CreateInstance<Task>();
        taskB = ScriptableObject.CreateInstance<Task>();

        group0 = ScriptableObject.CreateInstance<TaskGroup>();
        group1 = ScriptableObject.CreateInstance<TaskGroup>();

        var taskField = typeof(TaskGroup).GetField("tasks", bindingAttr: flags);

        taskField.SetValue(group0, new[] { taskA });
        taskField.SetValue(group1, new[] { taskB });

        var go = new GameObject("TaskManager_TEST");
        manager = go.AddComponent<TaskManager>();
        
        var groupField = typeof(TaskManager).GetField("groups", bindingAttr: flags);
        groupField.SetValue(manager, new[] { group0, group1 });

        var awake = typeof(TaskManager).GetMethod("Awake", bindingAttr: flags);
        awake.Invoke(manager, null);

        var start = typeof(TaskManager).GetMethod("Start", bindingAttr: flags);
        start.Invoke(manager, null);
    }

    private void SetObjective(Task task, string objective)
    {
        var field = typeof(Task).GetField("objective", bindingAttr: flags);
        field.SetValue(task, objective);
    }

    private void SetTasks(TaskGroup group, params Task[] tasks)
    {
        var field = typeof(TaskGroup).GetField("tasks", bindingAttr: flags);
        field.SetValue(group, tasks);
    }

    private TextMeshProUGUI CreateTaskText()
    {
        var go = new GameObject("TaskText_TEST");
        go.transform.SetParent(manager.transform);

        var text = go.AddComponent<TextMeshProUGUI>();
        manager.TaskText(text);

        return text;
    }

    private List<TaskManager.TaskGroupEvent> GetEventsList()
    {
        var field = typeof(TaskManager).GetField("taskGroupCompleteEvents", bindingAttr: flags);

        return (List<TaskManager.TaskGroupEvent>)field.GetValue(manager);
    }

    private void ResetInstance()
    {
        var instance = typeof(TaskManager).GetProperty("Instance",
            bindingAttr: BindingFlags.Public | BindingFlags.Static);
        instance.SetValue(null, null);
    }

    [TearDown]
    public void TearDown()
    {
        if (manager != null)
        {
            Object.DestroyImmediate(manager.gameObject);
        }

        if (group0 != null)
        {
            Object.DestroyImmediate(group0);
        }

        if (group1 != null)
        {
            Object.DestroyImmediate(group1);
        }

        if (taskA != null)
        {
            Object.DestroyImmediate(taskA);
        }

        if (taskB != null)
        {
            Object.DestroyImmediate(taskB);
        }

        if (extraTask != null)
        {
            Object.DestroyImmediate(extraTask);
        }

        ResetInstance();
    }

    [Test]
    public void CompleteTask_OnCurrentGroup_AdvancesToNextGroup()
    {
        manager.CompleteTask(taskA);

        Assert.AreEqual(1, manager.CurrentGroupIndex);
        Assert.IsTrue(taskA.IsComplete);
    }

    [Test]
    public void CompleteTask_OnFutureGroup_DoesNotMarkTaskComplete()
    {
        manager.CompleteTask(taskB);

        Assert.IsFalse(taskB.IsComplete);
        Assert.AreEqual(0, manager.CurrentGroupIndex);
    }

    [Test]
    public void CompleteTask_AfterAllGroups_IsNoOp()
    {
        manager.CompleteTask(taskA);
        manager.CompleteTask(taskB);

        Assert.AreEqual(-1, manager.CurrentGroupIndex);

        manager.CompleteTask(taskA);
        Assert.AreEqual(-1, manager.CurrentGroupIndex);
    }

    [Test]
    public void UpdateUI_WithNullTaskText_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => manager.UpdateUI());
    }

    [Test]
    public void CompleteTask_WithMultipleTasksInGroup_OnlyCompletesWhenAllDone()
    {
        extraTask = ScriptableObject.CreateInstance<Task>();
        SetTasks(group0, taskA, extraTask);

        manager.CompleteTask(taskA);

        Assert.AreEqual(0, manager.CurrentGroupIndex);
        Assert.IsTrue(taskA.IsComplete);
        Assert.IsFalse(extraTask.IsComplete);

        manager.CompleteTask(extraTask);

        Assert.AreEqual(1, manager.CurrentGroupIndex);
        Assert.IsTrue(extraTask.IsComplete);
    }

    [Test]
    public void CompleteTask_OnGroupComplete_InvokesEvent()
    {
        int fireCount = 0;
        var unityEvent = new UnityEvent();
        unityEvent.AddListener(() => fireCount++);

        GetEventsList().Add(new TaskManager.TaskGroupEvent
        {
            group = group0,
            onGroupCompleted = unityEvent
        });

        manager.CompleteTask(taskA);

        Assert.AreEqual(1, fireCount);
    }

    [Test]
    public void CompleteTask_OnGroupComplete_DoesNotInvokeOtherGroupEvents()
    {
        int group0Count = 0;
        int group1Count = 0;

        var events = GetEventsList();
        events.Add(new TaskManager.TaskGroupEvent
        {
            group = group0,
            onGroupCompleted = new UnityEvent()
        });
        
        events.Add(new TaskManager.TaskGroupEvent
        {
            group = group1,
            onGroupCompleted = new UnityEvent()
        });
        
        events[0].onGroupCompleted.AddListener(() => group0Count++);
        events[1].onGroupCompleted.AddListener(() => group1Count++);

        manager.CompleteTask(taskA);

        Assert.AreEqual(1, group0Count);
        Assert.AreEqual(0, group1Count);
    }

    [Test]
    public void UpdateUI_ShowsIncompleteTaskObjectives()
    {
        SetObjective(taskA, "Alpha");
        var text = CreateTaskText();

        manager.UpdateUI();

        Assert.AreEqual("Alpha", text.text);
    }

    [Test]
    public void UpdateUI_AfterCompletingTask_RemovesItFromText()
    {
        extraTask = ScriptableObject.CreateInstance<Task>();
        SetObjective(taskA, "Alpha");
        SetObjective(extraTask, "Bravo");
        SetTasks(group0, taskA, extraTask);
        var text = CreateTaskText();
        manager.UpdateUI();

        StringAssert.Contains("Alpha", text.text);
        StringAssert.Contains("Bravo", text.text);

        manager.CompleteTask(taskA);

        StringAssert.DoesNotContain("Alpha", text.text);
        StringAssert.Contains("Bravo", text.text);
    }

    [Test]
    public void UpdateUI_AfterAdvancing_ShowsNextGroupTasks()
    {
        SetObjective(taskA, "Alpha");
        SetObjective(taskB, "Bravo");
        var text = CreateTaskText();
        manager.UpdateUI();

        Assert.AreEqual("Alpha", text.text);

        manager.CompleteTask(taskA);

        Assert.AreEqual("Bravo", text.text);
    }

    [Test]
    public void UpdateUI_AfterAllGroupsComplete_IsEmpty()
    {
        SetObjective(taskA, "Alpha");
        SetObjective(taskB, "Bravo");
        var text = CreateTaskText();

        manager.CompleteTask(taskA);
        manager.CompleteTask(taskB);

        Assert.AreEqual("", text.text);
    }

    [Test]
    public void Contains_ReturnsTrueForMemberTask()
    {
        SetTasks(group0, taskA, taskB);

        Assert.IsTrue(group0.Contains(taskA));
        Assert.IsTrue(group0.Contains(taskB));
    }

    [Test]
    public void Contains_ReturnsFalseForNonMemberTask()
    {
        SetTasks(group0, taskA);

        Assert.IsFalse(group0.Contains(taskB));
    }

    [Test]
    public void SetComplete_DefaultsToTrue()
    {
        taskA.SetComplete();

        Assert.IsTrue(taskA.IsComplete);
    }

    [Test]
    public void SetComplete_WithFalse_MarksIncomplete()
    {
        taskA.SetComplete();
        taskA.SetComplete(false);

        Assert.IsFalse(taskA.IsComplete);
    }

    [Test]
    public void ResetGroup_ClearsGroupAndTasks()
    {
        group0.CompleteGroup();
        group0.ResetGroup();

        Assert.IsFalse(group0.IsComplete);
        Assert.IsFalse(taskA.IsComplete);
    }

    [Test]
    public void CompleteGroup_SetsGroupAndTasks()
    {
        group0.CompleteGroup();

        Assert.IsTrue(group0.IsComplete);
        Assert.IsTrue(taskA.IsComplete);
    }

    [Test]
    public void CompleteGroup_WithFalse_ClearsGroupAndTasks()
    {
        group0.CompleteGroup();
        group0.CompleteGroup(false);

        Assert.IsFalse(group0.IsComplete);
        Assert.IsFalse(taskA.IsComplete);
    }

    [Test]
    public void Start_ResetsPreCompletedGroups()
    {
        group0.CompleteGroup();
        group1.CompleteGroup();

        var start = typeof(TaskManager).GetMethod("Start", bindingAttr: flags);
        start.Invoke(manager, null);

        Assert.IsFalse(group0.IsComplete);
        Assert.IsFalse(group1.IsComplete);
        Assert.IsFalse(taskA.IsComplete);
        Assert.IsFalse(taskB.IsComplete);
    }

    [Test]
    public void NextGroup_SkipsAlreadyCompleteGroups()
    {
        group1.CompleteGroup();

        manager.CompleteTask(taskA);

        Assert.AreEqual(-1, manager.CurrentGroupIndex);
    }
}
