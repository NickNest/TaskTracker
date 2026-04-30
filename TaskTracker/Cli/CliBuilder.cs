using System.CommandLine;
using TaskTracker.Commands;

namespace TaskTracker.Cli;

public static class CliBuilder
{
    public static RootCommand Build(IEnumerable<ICommand> commands)
    {
        var root = new RootCommand("Root command");

        foreach (var command in commands)
        {
            root.Subcommands.Add(command.Create());
        }
        
        return root;
    }
}