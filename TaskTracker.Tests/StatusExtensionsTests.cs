using TaskTracker.Data;

namespace TaskTracker.Tests;

public class StatusExtensionsTests
{
    [TestCase(Status.None, "none")]
    [TestCase(Status.Todo, "todo")]
    [TestCase(Status.InProgress, "in-progress")]
    [TestCase(Status.Done, "done")]
    public void ToStatusString_ReturnsExpectedValue(Status status, string expected)
    {
        var actual = status.ToStatusString();
        Assert.That(actual, Is.EqualTo(expected));
    }

    [TestCase("todo", Status.Todo)]
    [TestCase("in-progress", Status.InProgress)]
    [TestCase("in progress", Status.InProgress)]
    [TestCase("DONE", Status.Done)]
    [TestCase("none", Status.None)]
    public void TryToStatus_ParsesValidValues(string input, Status expected)
    {
        var result = input.TryToStatus(out var actual);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(actual, Is.EqualTo(expected));
        });
    }

    [TestCase("")]
    [TestCase("  ")]
    [TestCase("unknown")]
    public void TryToStatus_ReturnsFalseForInvalidValues(string input)
    {
        var result = input.TryToStatus(out var actual);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.False);
            Assert.That(actual, Is.EqualTo(Status.None));
        });
    }

    [Test]
    public void ToStatus_ReturnsNoneForUnknownValue()
    {
        var actual = "something-else".ToStatus();
        Assert.That(actual, Is.EqualTo(Status.None));
    }
}
