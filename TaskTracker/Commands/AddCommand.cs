using System.CommandLine;

namespace TaskTracker.Commands;

public class AddCommand: ICommand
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
            var taskAddService = TaskServiceFactory.GetTaskAddService();
            
            var description = result.GetValue(descriptionArgument);
            if (description != null)
                taskAddService.AddTask(description);
        });
        
        return addCommand;
    }
}