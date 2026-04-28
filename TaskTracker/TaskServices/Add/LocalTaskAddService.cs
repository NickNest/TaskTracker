namespace TaskTracker.TaskServices.Add;

public class LocalTaskAddService: ITaskAdd
{
    public Guid AddTask(string taskDescription)
    {
        var guid = Guid.NewGuid();
        Console.WriteLine($"Adding task with description: {taskDescription} and GUID: {guid}");
        return guid;
    }
}