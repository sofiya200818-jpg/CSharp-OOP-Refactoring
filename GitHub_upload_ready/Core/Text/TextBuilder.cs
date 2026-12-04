using Text.Core.Elements;

namespace Text.Core;

/// <summary>Створює як простий текстовий документ, так і вузли для CLI.</summary>
public class TextBuilder
{
    private readonly StructuredText _document = new();

    public DocumentContainer CreateContainer(string name) => new(name);
    public DocumentLeaf CreateLeaf(string name, string content) => new(name, content);

    public TextBuilder AddHeading(string content, int level = 1)
    {
        _document.Add(new DocumentLeaf($"heading-{Guid.NewGuid():N}"[..16], new Heading(content, level).Render()));
        return this;
    }
    public TextBuilder AddParagraph(string content)
    {
        _document.Add(new DocumentLeaf($"paragraph-{Guid.NewGuid():N}"[..16], new Paragraph(content).Render()));
        return this;
    }
    public TextBuilder AddHyperlink(string text, string url)
    {
        _document.Add(new DocumentLeaf($"link-{Guid.NewGuid():N}"[..16], new Hyperlink(text, url).Render()));
        return this;
    }
    public TextBuilder AddImage(string description, string url)
    {
        _document.Add(new DocumentLeaf($"image-{Guid.NewGuid():N}"[..16], new ImageElement(description, url).Render()));
        return this;
    }
    public StructuredText Build() => _document;
}