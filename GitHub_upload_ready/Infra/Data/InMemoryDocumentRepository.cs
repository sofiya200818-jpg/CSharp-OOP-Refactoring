using Text.Core;

namespace Infra.Data;

/// <summary>Надає документ, що зберігається в оперативній пам'яті.</summary>
public sealed class InMemoryDocumentRepository : IDocumentRepository
{
    private readonly StructuredText _document = new();
    public StructuredText GetDocument() => _document;
}
