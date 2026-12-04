using Text.Core;

namespace Infra.Data;

public interface IDocumentRepository
{
    StructuredText GetDocument();
}
