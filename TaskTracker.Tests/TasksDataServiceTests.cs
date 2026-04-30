using TaskTracker.Data;
using TaskTracker.Data.DataAccess;

namespace TaskTracker.Tests;

public class TasksDataServiceTests
{
    [Test]
    public async Task AddTask_PersistsTaskWithTodoStatus()
    {
        var dataAccess = new InMemoryDataAccess();
        var sut = new TasksDataService(dataAccess);
        await sut.LoadData();

        await sut.AddTaskAsync("first");
        var list = ReadSavedTasks(dataAccess);

        Assert.Multiple(() =>
        {
            Assert.That(list, Has.Count.EqualTo(1));
            Assert.That(list[0].Id, Is.EqualTo(1));
            Assert.That(list[0].Description, Is.EqualTo("first"));
            Assert.That(list[0].Status, Is.EqualTo("todo"));
        });
    }

    [Test]
    public async Task UpdateTask_ChangesDescriptionForExistingTask()
    {
        var dataAccess = new InMemoryDataAccess();
        var sut = new TasksDataService(dataAccess);
        await sut.LoadData();
        await sut.AddTaskAsync("before");

        await sut.UpdateTaskAsync(1, "after");
        var list = ReadSavedTasks(dataAccess);

        Assert.That(list[0].Description, Is.EqualTo("after"));
    }

    [Test]
    public async Task DeleteTask_ReindexesIdsAfterDeletion()
    {
        var dataAccess = new InMemoryDataAccess();
        var sut = new TasksDataService(dataAccess);
        await sut.LoadData();
        await sut.AddTaskAsync("one");
        await sut.AddTaskAsync("two");

        await sut.DeleteTaskAsync(1);
        var list = ReadSavedTasks(dataAccess);

        Assert.Multiple(() =>
        {
            Assert.That(list, Has.Count.EqualTo(1));
            Assert.That(list[0].Id, Is.EqualTo(1));
            Assert.That(list[0].Description, Is.EqualTo("two"));
        });
    }

    [Test]
    public async Task MarkTask_UpdatesStatus()
    {
        var dataAccess = new InMemoryDataAccess();
        var sut = new TasksDataService(dataAccess);
        await sut.LoadData();
        await sut.AddTaskAsync("task");

        await sut.MarkTaskAsync(1, "done");
        var list = ReadSavedTasks(dataAccess);

        Assert.That(list[0].Status, Is.EqualTo("done"));
    }

    [Test]
    public async Task LoadData_LoadsTasksFromStorage()
    {
        var source = new List<TaskEntity>
        {
            new()
            {
                Id = 1,
                Description = "persisted",
                Status = "todo",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        var dataAccess = new InMemoryDataAccess
        {
            Data = TaskDataSerializer.Serialize(source)
        };
        var sut = new TasksDataService(dataAccess);
        await sut.LoadData();
        await sut.MarkTaskAsync(1, "in-progress");

        var list = ReadSavedTasks(dataAccess);
        Assert.That(list[0].Status, Is.EqualTo("in-progress"));
    }

    private static List<TaskEntity> ReadSavedTasks(InMemoryDataAccess dataAccess)
    {
        return TaskDataSerializer.Deserialize(dataAccess.Data);
    }

    private sealed class InMemoryDataAccess : IDataAccess
    {
        public string Data { get; set; } = string.Empty;

        public Task<string> GetSavedDataAsync()
        {
            return Task.FromResult(Data);
        }

        public Task SaveDataAsync(string data)
        {
            Data = data;
            return Task.CompletedTask;
        }
    }
}
