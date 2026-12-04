using Cli.App;
using Xunit;


namespace Tests;

public class CommandParserTests
{
    [Fact]
    public void Parse_SplitsWordsByWhitespace()
    {
        var result = CommandParser.Parse("text add heading Hello");
        Assert.Equal(new[] { "text", "add", "heading", "Hello" }, result);
    }

    [Fact]
    public void Parse_KeepsQuotedTextAsOneArgument()
    {
        var result = CommandParser.Parse("text add heading \"Hello world\"");
        Assert.Equal(new[] { "text", "add", "heading", "Hello world" }, result);
    }

    [Fact]
    public void Parse_ThrowsWhenQuoteIsNotClosed()
    {
        Assert.Throws<FormatException>(() => CommandParser.Parse("text add \"unfinished"));
    }
}
