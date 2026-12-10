using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.DOC_MS.Entities;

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

    /// <summary>
    /// The logical deletion value of the related Document used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Document_IsDeleted { get; set; }
}
