namespace Text.Core.Elements;

public class Hyperlink : TextElement
{
    public string Text { get; }
    public string Url { get; }

    public Hyperlink(string text, string url)
    {
        Text = text;
        Url = url;
    }

    public override string Render()
    {
        return $"[{Text}]({Url})";
    }
}