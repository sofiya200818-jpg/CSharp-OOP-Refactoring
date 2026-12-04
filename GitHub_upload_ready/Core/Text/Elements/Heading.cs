namespace Text.Core.Elements;

public class Heading : TextElement
{
    public string Content { get; }
    public int Level { get; }

    public Heading(string content, int level = 1)
    {
        Content = content;
        Level = Math.Clamp(level, 1, 6);
    }

    public override string Render()
    {
        return $"{new string('#', Level)} {Content}";
    }
}