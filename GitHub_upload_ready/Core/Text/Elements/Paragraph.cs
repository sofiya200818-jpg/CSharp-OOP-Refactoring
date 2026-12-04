namespace Text.Core.Elements;

public class Paragraph : TextElement
{
    public string Content { get; }

    public Paragraph(string content)
    {
        Content = content;
    }

    public override string Render()
    {
        return Content;
    }
}