using TaskTracker.TaskServices.Add;

namespace TaskTracker;

public static class TaskServiceFactory
{
    public static ITaskAdd GetTaskAddService()
    {
        return new LocalTaskAddService();
    }
}