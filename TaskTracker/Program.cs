using TaskTracker.Cli;
using TaskTracker.Commands;
using TaskTracker.Commands.MarkCommands;
using TaskTracker.Data;

namespace TaskTracker;

class Program
{
    private static async Task Main(string[] args)
    {
        var dataService = new TasksDataService();
        await dataService.LoadData();
        
        IReadOnlyCollection<ICommand> commands =
        [
            new AddCommand(dataService),
            new UpdateCommand(dataService),
            new ListCommand(dataService),
            new DeleteCommand(dataService),
            new MarkInProgressCommand(dataService),
            new MarkDoneCommand(dataService)
        ];
        
        var cliBuilder = new CliBuilder();
        var rootCommand = cliBuilder.Build(commands);

        var command = string.Empty;

        while (command != "exit")
        {
            Console.Write("Enter \"Exit\" to exit\n" +
                          "Enter \"-h\" to help\n" +
                          "Enter command: ");
            command = Console.ReadLine();
            
            Console.WriteLine();
            
            if (command is null)
            {
                Console.WriteLine("Please enter the correct command.");
                continue;
            }
            
            command = command.ToLowerInvariant();
            
            if (command is "exit")
            {
                Console.WriteLine("Exiting... Goodbye!");
                break;
            }
            
            await rootCommand.Parse(command).InvokeAsync();
        }
    }
}