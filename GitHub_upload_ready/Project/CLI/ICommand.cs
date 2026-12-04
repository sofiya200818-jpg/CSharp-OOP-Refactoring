namespace Cli.App;

public interface ICommand
{
    string Name { get; }
    string Description { get; }
    void Execute(string[] args, CommandContext context);
}