using System.CommandLine;
using TaskTracker.Data;

namespace TaskTracker.Commands;

public class UpdateCommand(TasksDataService dataService) : CommandBase(dataService), ICommand
{
    public Command Create()
    {
        var updateCommand = new Command("update", "Update task by ID");

        var idArgument = new Argument<int>("id");
        var descriptionArgument = new Argument<string>("description");
        
        updateCommand.Add(idArgument);
        updateCommand.Add(descriptionArgument);
        
        updateCommand.SetAction(async result =>
        {
            var id = result.GetValue(idArgument);
            var description = result.GetValue(descriptionArgument);
            
            if (id <= 0 || description is null) return;
            
            await DataService.UpdateTaskAsync(id, description);
        });
        
        return updateCommand;
    }
}
