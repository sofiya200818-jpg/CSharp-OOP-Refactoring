using Text.Core;
using Xunit;
namespace Tests;
public class TextBuilderTests
{
    [Fact]
    public void Build_ReturnsDocumentWithRenderedElements()
    {
        var document = new TextBuilder()
            .AddHeading("Test heading")
            .AddParagraph("Test paragraph")
            .AddHyperlink("Example", "https://example.com")
            .Build();
        var output = document.RenderWhole();
        Assert.Contains("# Test heading", output);
        Assert.Contains("Test paragraph", output);
        Assert.Contains("[Example](https://example.com)", output);
    }

    [Fact]
    public void Heading_ClampsLevelToAllowedRange()
    {
        Assert.Equal("###### Title", new Text.Core.Elements.Heading("Title", 99).Render());
        Assert.Equal("# Title", new Text.Core.Elements.Heading("Title", 0).Render());
    }
}
