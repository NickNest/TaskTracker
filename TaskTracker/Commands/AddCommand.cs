using System.CommandLine;
using TaskTracker.Data;

namespace TaskTracker.Commands;

public class AddCommand(TasksDataService dataService) : ICommand
{
    public Command Create()
    {
        var addCommand = new Command("add", "Adding task with first arg description and returns task id");
        
        var descriptionArgument = new Argument<string>("description")
        {
            Description = "Description of the task"
        };
        
        addCommand.Arguments.Add(descriptionArgument);
        addCommand.SetAction(result =>
        {
            var description = result.GetValue(descriptionArgument);
            if (description != null)
                dataService.AddTask(description);
        });
        
        return addCommand;
    }
}