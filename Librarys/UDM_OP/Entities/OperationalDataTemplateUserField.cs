using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// Describes an Operational Data Template User Field.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class OperationalDataTemplateUserField : Entity<OperationalDataTemplateUserField>
{
    /// <summary>
    /// The natural key identifier of the Operational DataTemplate User Field. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Operational Data Template User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public OperationalDataTemplate? OperationalDataTemplate { get; set; }

    /// <summary>
    /// The type of the Operational Data Template User Field.
    /// </summary>
    public SupportedTypes? UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by OperationalDataTemplate.
    /// </summary>
    public Guid? OperationalDataTemplate_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related OperationalDataTemplate used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? OperationalDataTemplate_IsDeleted { get; set; }
}
