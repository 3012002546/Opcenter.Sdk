using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents the Configuration of an Equipment Graph. The type of the Equipment Graph Configuration is
/// specified by the Type property.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentGraphConfiguration : Entity<EquipmentGraphConfiguration>
{
    /// <summary>
    /// The natural key identifier of the Equipment Graph Configuration. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Additional information on the Equipment Graph Configuration.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The name assigned to the Equipment Graph Configuration.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The type of the Equipment Graph Configuration. Possible values are: Hierarchy, Flow, or a custom type
    /// created through the definition of an EquipmentConfigurationType entity.
    /// </summary>
    public EquipmentGraphType? Type { get; set; }

    /// <summary>
    /// Value to set the entity as Default. Default: false
    /// </summary>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Type.
    /// </summary>
    public Guid? Type_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentGraphType used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Type_IsDeleted { get; set; }
}
