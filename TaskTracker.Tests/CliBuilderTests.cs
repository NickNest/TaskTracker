using System.CommandLine;
using TaskTracker.Cli;
using TaskTracker.Commands;

namespace TaskTracker.Tests;

public class CliBuilderTests
{
    [Test]
    public void Build_AddsAllProvidedCommandsToRoot()
    {
        IReadOnlyCollection<ICommand> commands =
        [
            new StubCommand("one"),
            new StubCommand("two")
        ];
        
        var root = CliBuilder.Build(commands);

        var names = root.Subcommands.Select(x => x.Name).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(root.Subcommands, Has.Count.EqualTo(2));
            Assert.That(names, Is.EquivalentTo(new[] { "one", "two" }));
        });
    }

    private sealed class StubCommand(string name) : ICommand
    {
        public Command Create() => new(name);
    }
}
