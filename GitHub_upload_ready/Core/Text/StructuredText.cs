using System;
using System.Collections.Generic;
using System.Linq;

namespace Text.Core;

public abstract class DocumentNode
{
    public string Id { get; } = Guid.NewGuid().ToString("N")[..8];
    public string Name { get; }
    public DocumentContainer? Parent { get; internal set; }

    protected DocumentNode(string name)
    {
        Name = name;
    }

    public abstract string Render();
}

public class DocumentLeaf : DocumentNode
{
    public string Content { get; }

    public DocumentLeaf(string name, string content) : base(name)
    {
        Content = content;
    }

    public override string Render() => Content;
}

public class DocumentContainer : DocumentNode
{
    private readonly List<DocumentNode> _children = new();

    public IReadOnlyList<DocumentNode> Children => _children.AsReadOnly();

    public DocumentContainer(string name) : base(name)
    {
    }

    public void Add(DocumentNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node == this || IsDescendantOf(node))
        {
            throw new InvalidOperationException("Неможливо створити цикл.");
        }

        if (_children.Any(x =>
            x.Name.Equals(node.Name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Елемент із таким ім'ям уже існує.");
        }

        node.Parent?.Remove(node);
        node.Parent = this;
        _children.Add(node);
    }

    private bool IsDescendantOf(DocumentNode node)
    {
        DocumentContainer? current = this;

        while (current is not null)
        {
            if (current == node)
            {
                return true;
            }

            current = current.Parent;
        }

        return false;
    }

    public DocumentNode? Find(string nameOrId)
    {
        return _children.FirstOrDefault(x =>
            x.Name.Equals(nameOrId, StringComparison.OrdinalIgnoreCase) ||
            x.Id.Equals(nameOrId, StringComparison.OrdinalIgnoreCase));
    }

    public bool Remove(DocumentNode node)
    {
        if (!_children.Remove(node))
        {
            return false;
        }

        node.Parent = null;
        return true;
    }

    public override string Render()
    {
        return string.Join(Environment.NewLine, _children.Select(x => x.Render()));
    }
}

public class StructuredText : DocumentContainer
{
    public StructuredText() : base("")
    {
    }

    public string GetPath() => GetPathFor(this);

    public string GetPathFor(DocumentContainer container)
    {
        Stack<string> parts = new();
        DocumentNode? current = container;

        while (current is not null)
        {
            if (!string.IsNullOrEmpty(current.Name))
            {
                parts.Push(current.Name);
            }

            current = current.Parent;
        }

        return "/" + string.Join("/", parts);
    }

    public string RenderWhole() => Render();
}