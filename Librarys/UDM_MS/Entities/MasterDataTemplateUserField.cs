using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.UDM_MS.Entities;

/// <summary>
/// Defines the User Field related to a Master Data Template entity.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class MasterDataTemplateUserField : Entity<MasterDataTemplateUserField>
{
    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public MasterDataTemplate? MasterDataTemplate { get; set; }

    /// <summary>
    /// The natural key identifier of the Master Data Template User Field. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Master Data Template User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// The type of the Master Data Template User Field.
    /// </summary>
    public SupportedTypes? UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MasterDataTemplate.
    /// </summary>
    public Guid? MasterDataTemplate_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related MasterDataTemplate used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? MasterDataTemplate_IsDeleted { get; set; }
}
