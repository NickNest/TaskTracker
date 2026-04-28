namespace TaskTracker.TaskServices.Add;

public interface ITaskAdd
{
    public Guid AddTask(string taskDescription);
}