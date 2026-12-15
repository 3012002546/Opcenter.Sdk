using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents a Property of an Equipment Type.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentTypeProperty : Entity<EquipmentTypeProperty>
{
    /// <summary>
    /// The natural key identifier of the Equipment Type Property. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// The Equipment Type to which the property is added.
    /// </summary>
    public EquipmentType? EquipmentType { get; set; }

    /// <summary>
    /// If true the property value can be modified at runtime. Default: false
    /// </summary>
    public bool? Operational { get; set; }

    /// <summary>
    /// The type of the Property.
    /// </summary>
    public SupportedTypes? PropertyType { get; set; }

    /// <summary>
    /// The Opcenter EquipmentTypePropertyAttributes field.
    /// </summary>
    public List<EquipmentTypePropertyAttribute>? EquipmentTypePropertyAttributes { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by EquipmentType.
    /// </summary>
    public Guid? EquipmentType_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentType used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? EquipmentType_IsDeleted { get; set; }
}
