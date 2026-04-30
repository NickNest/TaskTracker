using System.CommandLine;
using TaskTracker.Data;

namespace TaskTracker.Commands.MarkCommands;

public class MarkDoneCommand(TasksDataService dataService) : CommandBase(dataService), ICommand
{
    public Command Create()
    {
        var idArgument = new Argument<int>("Id")
        {
            Description = "Id of the target task"
        };

        var command = new Command("mark-done")
        {
            idArgument,
        };
        
        command.SetAction(async result =>
        {
            var id = result.GetValue(idArgument);
            
            if (id <= 0)
            {
                Console.WriteLine($"Invalid task id");
                return;
            }
            
            await DataService.MarkTaskAsync(id, "done");
        });
        
        return command;
    }
}
