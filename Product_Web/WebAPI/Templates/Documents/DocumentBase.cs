using QuestPDF.Infrastructure;

namespace WebAPI.Templates.Documents;

public abstract class DocumentBase : IDocument
{
    public DocumentMetadata GetMetadata()
    {
        return DocumentMetadata.Default;
    }

    public abstract void Compose(IDocumentContainer container);
    public abstract DocumentSettings GetSettings();
}