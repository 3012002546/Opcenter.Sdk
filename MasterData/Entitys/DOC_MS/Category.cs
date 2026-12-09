namespace Opcenter.Sdk.MasterData.Entitys.DOC_MS;

/// <summary>
/// Represents the Link between Document and DocumentCategory
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public class Category : Entity<Category>
{
    /// <summary>
    /// The natural key identifier of the DocumentCategory. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Composition: A navigation property to access the related entity.
    /// </summary>
    public Document? Document { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Document.
    /// </summary>
    public Guid? Document_Id { get; set; }
}
