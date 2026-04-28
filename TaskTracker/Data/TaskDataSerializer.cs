using System.Text.Json;

namespace TaskTracker.Data;

public class TaskDataSerializer
{
    public static string Serialize(IEnumerable<TaskEntity> tasks)
    {
        return JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
    }

    public static List<TaskEntity> Deserialize(string json)
    {
        if (string.IsNullOrEmpty(json))
        {
            return [];
        }
        
        var taskEntities = JsonSerializer.Deserialize<List<TaskEntity>>(json);
        
        return taskEntities ?? [];
    }
}