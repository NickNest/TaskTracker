using TaskTracker.Data;

namespace TaskTracker.Commands;

public class CommandBase(TasksDataService dataService)
{
    protected readonly TasksDataService DataService = dataService;
}