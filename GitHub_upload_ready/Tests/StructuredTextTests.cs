using Text.Core;
using Xunit;

namespace Tests;
public class StructuredTextTests
{
    [Fact]
    public void Add_StoresNodeAndSetsParent()
    {
        var root = new StructuredText();
        var leaf = new DocumentLeaf("greeting", "Hello");
        root.Add(leaf);
        Assert.Contains(leaf, root.Children);
        Assert.Same(root, leaf.Parent);
    }

    [Fact]
    public void Render_CombinesChildrenInOrder()
    {
        var root = new StructuredText();
        root.Add(new DocumentLeaf("first", "One"));
        root.Add(new DocumentLeaf("second", "Two"));
        Assert.Equal($"One{Environment.NewLine}Two", root.RenderWhole());
    }

    [Fact]
    public void Find_WorksByNameIgnoringCase()
    {
        var root = new StructuredText();
        var leaf = new DocumentLeaf("Title", "Hello");
        root.Add(leaf);
        Assert.Same(leaf, root.Find("title"));
    }

    [Fact]
    public void Add_RejectsDuplicateNames()
    {
        var root = new StructuredText();
        root.Add(new DocumentLeaf("same", "One"));
        Assert.Throws<InvalidOperationException>(() => root.Add(new DocumentLeaf("SAME", "Two")));
    }

    [Fact]
    public void Remove_DetachesNodeFromParent()
    {
        var root = new StructuredText();
        var leaf = new DocumentLeaf("item", "Content");
        root.Add(leaf);
        Assert.True(root.Remove(leaf));
        Assert.Null(leaf.Parent);
        Assert.Empty(root.Children);
    }

    [Fact]
    public void GetPath_ReturnsNestedPath()
    {
        var root = new StructuredText();
        var section = new DocumentContainer("Section");
        var subsection = new DocumentContainer("Subsection");
        root.Add(section);
        section.Add(subsection);
        Assert.Equal("/Section/Subsection", root.GetPathFor(subsection));
    }
}
