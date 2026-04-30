using TaskTracker.Data.DataAccess;

namespace TaskTracker.Data;

public class TasksDataService(IDataAccess dataAccess)
{
    private readonly List<TaskEntity> _taskEntities = [];
    private readonly SemaphoreSlim _sync = new(1, 1);

    public TasksDataService() : this(new LocalDataAccess())
    {
    }

    public async Task LoadData()
    {
        await _sync.WaitAsync();
        try
        {
            _taskEntities.Clear();

            var json = await dataAccess.GetSavedDataAsync();

            var list = TaskDataSerializer.Deserialize(json);
        
            _taskEntities.AddRange(list);
        }
        finally
        {
            _sync.Release();
        }
    }
    
    public async Task AddTaskAsync(string taskDescription)
    {
        await _sync.WaitAsync();
        try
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
        
            await SaveDataAsync();
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task UpdateTaskAsync(int id, string description)
    {
        await _sync.WaitAsync();
        try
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
                await SaveDataAsync();
                Console.WriteLine($"Task with ID {id} has been updated successfully");
            }
        }
        finally
        {
            _sync.Release();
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

    public async Task DeleteTaskAsync(int id)
    {
        await _sync.WaitAsync();
        try
        {
            var taskEntity = _taskEntities.FirstOrDefault(task => task.Id == id);
            if (taskEntity == null)
            {
                Console.WriteLine($"Task with ID {id} not found");
                return;
            }
            _taskEntities.Remove(taskEntity);
            UpdateIds();
            await SaveDataAsync();
            Console.WriteLine($"Task with ID {id} has been deleted successfully");
        }
        finally
        {
            _sync.Release();
        }
    }

    public async Task MarkTaskAsync(int id, string mark)
    {
        await _sync.WaitAsync();
        try
        {
            var taskEntity = _taskEntities.FirstOrDefault(task => task.Id == id);

            if (taskEntity == null)
            {
                Console.WriteLine($"Task with ID {id} not found");
                return;
            }
        
            taskEntity.Status = mark;
            Console.WriteLine($"Task with ID {id} has been marked {mark} successfully");
            await SaveDataAsync();
        }
        finally
        {
            _sync.Release();
        }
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
    
    private async Task SaveDataAsync()
    {
        var json = TaskDataSerializer.Serialize(_taskEntities);
        
        await dataAccess.SaveDataAsync(json);
    }
}
