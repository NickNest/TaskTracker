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
        
        await rootCommand.Parse(args).InvokeAsync();
    }
}