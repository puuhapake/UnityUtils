using NUnit.Framework;
using UnityEngine;


public class LogBufferTests
{
    private LogBuffer buffer;

    [SetUp]
    public void SetUp()
    {
        buffer = new LogBuffer(maxEntries: 10);
    }

    [Test]
    public void AppendLog_CreatesEntry_WithDefaults()
    {
        buffer.AppendLog("hello", "trace", LogType.Log);

        Assert.AreEqual(1, buffer.Entries.Count);
        var entry = buffer.Entries[0];

        Assert.AreEqual("hello", entry.message);
        Assert.AreEqual(LogType.Log, entry.type);

        Assert.AreEqual("trace", entry.stackTrace);
        Assert.AreEqual(1, entry.count);

        Assert.IsTrue(entry.unseen);
        Assert.IsFalse(entry.userSourced);
    }

    [Test]
    public void AppendLog_Coalesces_SameMessageAndType()
    {
        buffer.AppendLog("hello", "", LogType.Log);
        buffer.AppendLog("hello", "", LogType.Log);

        Assert.AreEqual(1, buffer.Entries.Count);
        Assert.AreEqual(2, buffer.Entries[0].count);
    }

    [Test]
    public void AppendLog_DoesNotCoalesce_DifferentType()
    {
        buffer.AppendLog("hello", "", LogType.Log);
        buffer.AppendLog("hello", "", LogType.Warning);

        Assert.AreEqual(2, buffer.Entries.Count);
        Assert.AreEqual(1, buffer.Entries[0].count);
        Assert.AreEqual(1, buffer.Entries[1].count);
    }

    [Test]
    public void AppendLog_DoesNotCoalesce_DifferentMessage()
    {
        buffer.AppendLog("hello", "", LogType.Log);
        buffer.AppendLog("world", "", LogType.Log);

        Assert.AreEqual(2, buffer.Entries.Count);
    }

    [Test]
    public void AppendLog_Coalesce_UpdatesLastTimestamp_KeepsFirstAndPosition()
    {
        buffer.AppendLog("a", "", LogType.Log);
        buffer.AppendLog("b", "", LogType.Log);

        var a = buffer.Entries[0];
        var firstBefore = a.firstTimestamp;
        var lastBefore = a.lastTimestamp;

        buffer.AppendLog("a", "", LogType.Log);

        Assert.AreEqual(2, buffer.Entries.Count);
        Assert.AreSame(a, buffer.Entries[0]);
        Assert.AreEqual(firstBefore, a.firstTimestamp);
        Assert.Greater(a.lastTimestamp, lastBefore);
        Assert.AreEqual(2, a.count);
    }

    [Test]
    public void AppendLog_Coalesce_SetsUnseenTrue()
    {
        buffer.AppendLog("a", "", LogType.Log);
        buffer.MarkAllSeen();

        Assert.IsFalse(buffer.Entries[0].unseen);

        buffer.AppendLog("a", "", LogType.Log);

        Assert.IsTrue(buffer.Entries[0].unseen);
    }

    [Test]
    public void AppendLog_Coalesce_KeepsFirstStackTrace()
    {
        buffer.AppendLog("a", "stackTrace1", LogType.Log);
        buffer.AppendLog("a", "stackTrace2", LogType.Log);

        Assert.AreEqual("stackTrace1", buffer.Entries[0].stackTrace);
    }

    [Test]
    public void AppendUser_DoesNotCoalesce()
    {
        buffer.AppendUser("hello", LogType.Log);
        buffer.AppendUser("hello", LogType.Log);

        Assert.AreEqual(2, buffer.Entries.Count);
    }

    [Test]
    public void AppendUser_SetsUserSourcedTrue()
    {
        buffer.AppendUser("hello", LogType.Log);
        Assert.IsTrue(buffer.Entries[0].userSourced);
    }

    [Test]
    public void AppendUser_FiresChanged()
    {
        buffer.AppendUser("hello", LogType.Log);
        
        int count = 0;
        buffer.Changed += () => count++;
        buffer.Clear();

        Assert.AreEqual(1, count);
    }

    [Test]
    public void AppendLog_EvictsEntryWithEarliestLastTimestamp_WhenExceedingMax()
    {
        buffer = new LogBuffer(maxEntries: 2);
        buffer.AppendLog("a", "", LogType.Log);
        buffer.AppendLog("b", "", LogType.Log);
        buffer.AppendLog("a", "", LogType.Log);

        buffer.Entries[0].lastTimestamp = 10f;
        buffer.Entries[1].lastTimestamp = 5f;

        buffer.AppendLog("c", "", LogType.Log);

        Assert.AreEqual(2, buffer.Entries.Count);
        Assert.AreEqual("a", buffer.Entries[0].message);
        Assert.AreEqual("c", buffer.Entries[1].message);
    }

    [Test]
    public void Clear_RemovesAllEntries()
    {
        buffer.AppendLog("a", "", LogType.Log);
        buffer.Clear();
        Assert.AreEqual(0, buffer.Entries.Count);
    }

    [Test]
    public void AppendLog_FiresChanged()
    {
        int count = 0;
        buffer.Changed += () => count++;
        buffer.AppendLog("a", "", LogType.Log);

        Assert.AreEqual(1, count);
    }

    [Test]
    public void Clear_FiresChanged()
    {
        buffer.AppendLog("a", "", LogType.Log);
        int count = 0;
        buffer.Changed += () => count++;
        buffer.Clear();
        
        Assert.AreEqual(1, count);
    }

    [Test]
    public void MarkAllSeen_SetsUnseenFalseOnAll()
    {
        buffer.AppendLog("a", "", LogType.Log);
        buffer.AppendLog("b", "", LogType.Log);

        buffer.MarkAllSeen();

        Assert.IsFalse(buffer.Entries[0].unseen);
        Assert.IsFalse(buffer.Entries[1].unseen);
    }
}
