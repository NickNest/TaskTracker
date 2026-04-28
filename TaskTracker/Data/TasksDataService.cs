using TaskTracker.Data.DataAccess;

namespace TaskTracker.Data;

public class TasksDataService
{
    private readonly IDataAccess _dataAccess = new LocalDataAccess();
    private readonly List<TaskEntity> _taskEntities = [];

    public IEnumerable<TaskEntity> GetTasks() => _taskEntities;
    
    public async Task LoadData()
    {
        _taskEntities.Clear();

        var json = await _dataAccess.GetSavedDataAsync();

        var list = TaskDataSerializer.Deserialize(json);
        
        _taskEntities.AddRange(list);
    }
    
    public void AddTask(string taskDescription)
    {
        var taskEntity = new TaskEntity()
        {
            Id = _taskEntities.Count + 1,
            Description = taskDescription,
            Status = Status.todo,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };
        
        _taskEntities.Add(taskEntity);
        
        Console.WriteLine($"Task added successfully (ID: {taskEntity.Description})");
        
        SaveData();
    }

    private void SaveData()
    {
        var json = TaskDataSerializer.Serialize(_taskEntities);
        
        _dataAccess.SaveDataAsync(json);
    }
}
