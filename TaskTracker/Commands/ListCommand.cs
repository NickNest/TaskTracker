using System.CommandLine;
using TaskTracker.Data;

namespace TaskTracker.Commands;

public class ListCommand(TasksDataService dataService) : CommandBase(dataService), ICommand
{
    public Command Create()
    {
        var filterArgument = new Argument<string>("filter")
        {
            Description = "Filter tasks by status.",
            Arity = ArgumentArity.ZeroOrOne
        };
        
        var listCommand = new Command("list", "Show list of tasks")
        {
            filterArgument
        };
        
        listCommand.SetAction(result =>
        {
            var filter = result.GetValue(filterArgument);

            if (filter is null)
            {
                Console.WriteLine("Showing tasks without filter");
                DataService.ShowList();
            }
            else
            {
                if (!filter.TryToStatus(out var status))
                {
                    Console.WriteLine($"Invalid filter: {filter}");
                    return;
                }

                Console.WriteLine($"Showing tasks with filter: {status.ToStatusString()}");
                DataService.ShowList(status);
            }
        });

        return listCommand;
    }
}
