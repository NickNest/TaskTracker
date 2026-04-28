using TaskTracker.Cli;
using TaskTracker.Commands;

namespace TaskTracker;

class Program
{
    static int Main(string[] args)
    {
        IReadOnlyCollection<ICommand> commands =
        [
            new AddCommand(),
        ];
        
        var cliBuilder = new CliBuilder();
        var rootCommand = cliBuilder.Build(commands);
        
        return rootCommand.Parse(args).Invoke();
    }
}