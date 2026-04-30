using TaskTracker.Data;

namespace TaskTracker.Tests;

public class TaskDataSerializerTests
{
    [Test]
    public void SerializeAndDeserialize_RoundTripPreservesData()
    {
        var now = DateTime.UtcNow;
        var source = new List<TaskEntity>
        {
            new()
            {
                Id = 1,
                Description = "Task 1",
                Status = "todo",
                CreatedAt = now,
                UpdatedAt = now
            }
        };

        var json = TaskDataSerializer.Serialize(source);
        var result = TaskDataSerializer.Deserialize(json);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].Id, Is.EqualTo(1));
            Assert.That(result[0].Description, Is.EqualTo("Task 1"));
            Assert.That(result[0].Status, Is.EqualTo("todo"));
        });
    }

    [TestCase("")]
    [TestCase(null)]
    public void Deserialize_ReturnsEmptyCollectionForEmptyInput(string? json)
    {
        var result = TaskDataSerializer.Deserialize(json!);
        Assert.That(result, Is.Empty);
    }
}
