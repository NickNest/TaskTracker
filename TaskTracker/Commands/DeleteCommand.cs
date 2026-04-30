using System.CommandLine;
using TaskTracker.Data;

namespace TaskTracker.Commands;

public class DeleteCommand(TasksDataService dataService) : CommandBase(dataService), ICommand
{
    public Command Create()
    {
        var idArgument = new Argument<int>("id")
        {
            Description = "Task's id for delete",
            DefaultValueFactory = _ => 0,
        };

        var deleteCommand = new Command("delete", "Task delete command")
        {
            idArgument
        };
        
        deleteCommand.SetAction(async result =>
        {
            var id = result.GetValue(idArgument);
            
            if (id <= 0)
            {
                Console.WriteLine($"Invalid task id");
                return;
            }
            
            await DataService.DeleteTaskAsync(id);
        });
        
        return deleteCommand;
    }
}
