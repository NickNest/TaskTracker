using TaskTracker.Cli;
using TaskTracker.Commands;
using TaskTracker.Data;

namespace TaskTracker;

class Program
{
    static async Task Main(string[] args)
    {
        var dataService = new TasksDataService();
        await dataService.LoadData();
        
        IReadOnlyCollection<ICommand> commands =
        [
            new AddCommand(dataService),
        ];
        
        var cliBuilder = new CliBuilder();
        var rootCommand = cliBuilder.Build(commands);
        
        await rootCommand.Parse(args).InvokeAsync();
    }
}