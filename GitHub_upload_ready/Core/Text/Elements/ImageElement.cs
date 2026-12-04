namespace Text.Core.Elements;

public class ImageElement : TextElement
{
    public string Description { get; }
    public string Url { get; }

    public ImageElement(string description, string url)
    {
        Description = description;
        Url = url;
    }

    public override string Render()
    {
        return $"![{Description}]({Url})";
    }
}