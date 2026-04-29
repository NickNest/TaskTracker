using TaskTracker.Data.DataAccess;

namespace TaskTracker.Data;

public class TasksDataService
{
    private readonly IDataAccess _dataAccess = new LocalDataAccess();
    private readonly List<TaskEntity> _taskEntities = [];
    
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
            Status = Status.Todo.ToStatusString(),
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };
        
        _taskEntities.Add(taskEntity);
        
        Console.WriteLine($"Task added successfully (ID: {taskEntity.Description})");
        
        SaveData();
    }

    public void UpdateTask(int id, string description)
    {
        var taskEntity = _taskEntities.FirstOrDefault(task => task.Id == id);

        if (taskEntity == null)
        {
            Console.WriteLine($"Task with ID {id} not found");
        }
        else
        {
            taskEntity.Description = description;
            taskEntity.UpdatedAt = DateTime.Now;
            SaveData();
            Console.WriteLine($"Task with ID {id} has been updated successfully");
        }
    }

    public void ShowList(Status filter = Status.None)
    {
        if (filter is Status.None)
        {
            foreach (var taskEntity in _taskEntities)
            {
                ShowTask(taskEntity);
            }
        }
        else
        {
            foreach (var taskEntity in _taskEntities.Where(taskEntity => taskEntity.Status.ToStatus() == filter))
            {
                ShowTask(taskEntity);
            }
        }
    }

    public void DeleteTask(int id)
    {
        var taskEntity = _taskEntities.FirstOrDefault(task => task.Id == id);
        if (taskEntity == null)
        {
            Console.WriteLine($"Task with ID {id} not found");
            return;
        }
        _taskEntities.Remove(taskEntity);
        UpdateIds();
        SaveData();
        Console.WriteLine($"Task with ID {id} has been deleted successfully");
    }

    public void MarkTask(int id, string mark)
    {
        var taskEntity = _taskEntities.FirstOrDefault(task => task.Id == id);

        if (taskEntity == null)
        {
            Console.WriteLine($"Task with ID {id} not found");
            return;
        }
        
        taskEntity.Status = mark;
        Console.WriteLine($"Task with ID {id} has been marked {mark} successfully");
        SaveData();
    }

    private void ShowTask(TaskEntity taskEntity)
    {
        Console.WriteLine($"ID: {taskEntity.Id}\n" +
                          $"Description: {taskEntity.Description}\n" +
                          $"Status: {taskEntity.Status}\n" +
                          $"Created at: {taskEntity.CreatedAt}\n" +
                          $"Updated at: {taskEntity.UpdatedAt}\n");
    }

    private void UpdateIds()
    {
        for (var i = 0; i < _taskEntities.Count; i++)
        {
            _taskEntities[i].Id = i + 1;
        }
    }
    
    private void SaveData()
    {
        var json = TaskDataSerializer.Serialize(_taskEntities);
        
        _dataAccess.SaveDataAsync(json);
    }
}
