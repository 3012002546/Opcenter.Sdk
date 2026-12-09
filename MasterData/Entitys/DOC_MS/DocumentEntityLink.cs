namespace Opcenter.Sdk.MasterData.Entitys.DOC_MS;

/// <summary>
/// Entity to link Document Entity with others Entities
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public class DocumentEntityLink : Entity<DocumentEntityLink>
{
    /// <summary>
    /// The natural key identifier of the Document. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string DocumentNId { get; set; } = string.Empty;

    /// <summary>
    /// The revision of the Document. Maximum length: 255
    /// </summary>
    public string? DocumentRevision { get; set; }

    /// <summary>
    /// - Default: "The type of the Linked Entity." Maximum length: 255
    /// </summary>
    public string? LinkedEntityType { get; set; }

    /// <summary>
    /// The Id of the Linked Entity. Part of the logical key in the Opcenter model.
    /// </summary>
    public Guid LinkedEntityId { get; set; }
}
