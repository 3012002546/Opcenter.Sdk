namespace Opcenter.Sdk.MasterData.Entitys.DOC_MS;

/// <summary>
/// The category of the document
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public class DocumentCategory : Entity<DocumentCategory>
{
    /// <summary>
    /// The natural key identifier of the DocumentCategory. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the DocumentCategory.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the DocumentCategory.
    /// </summary>
    public string? Description { get; set; }
}
