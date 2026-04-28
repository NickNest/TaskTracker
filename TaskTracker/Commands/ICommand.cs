using System.CommandLine;

namespace TaskTracker.Commands;

public interface ICommand
{
    public Command Create();
}