using Cli.App;
using Xunit;

namespace Tests;

public class CommandRegistryTests
{
    private sealed class TestCommand : ICommand
    {
        public string Name => "test";
        public string Description => "Test command";
        public void Execute(string[] args, CommandContext context) { }
    }

    [Fact]
    public void Register_AndTryGet_ReturnRegisteredCommand()
    {
        var registry = new CommandRegistry();
        var command = new TestCommand();
        registry.Register(command);

        Assert.True(registry.TryGet("test", out var found));
        Assert.Same(command, found);
    }

    [Fact]
    public void TryGet_IsCaseInsensitive()
    {
        var registry = new CommandRegistry();
        registry.Register(new TestCommand());
        Assert.True(registry.TryGet("TEST", out _));
    }

    [Fact]
    public void TryGet_ReturnsFalseForUnknownCommand()
    {
        var registry = new CommandRegistry();
        Assert.False(registry.TryGet("missing", out _));
    }
}
