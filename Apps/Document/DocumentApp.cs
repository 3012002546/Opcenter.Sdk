using DOC_MS = Opcenter.Sdk.Librarys.DOC_MS.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Document App.
/// </summary>
public static class DocumentApp
{
    /// <summary>
    /// Queries the Category entity set.
    /// </summary>
    public static ODataEntitySet<DOC_MS.Category> Categories { get; } = new(OpcenterApps.Document, nameof(DOC_MS.Category));

    /// <summary>
    /// Queries the DocumentCategory entity set.
    /// </summary>
    public static ODataEntitySet<DOC_MS.DocumentCategory> DocumentCategories { get; } = new(OpcenterApps.Document, nameof(DOC_MS.DocumentCategory));

    /// <summary>
    /// Queries the DocumentEntityLink entity set.
    /// </summary>
    public static ODataEntitySet<DOC_MS.DocumentEntityLink> DocumentEntityLinks { get; } = new(OpcenterApps.Document, nameof(DOC_MS.DocumentEntityLink));

    /// <summary>
    /// Queries the Document entity set.
    /// </summary>
    public static ODataEntitySet<DOC_MS.Document> Documents { get; } = new(OpcenterApps.Document, nameof(DOC_MS.Document));
}
