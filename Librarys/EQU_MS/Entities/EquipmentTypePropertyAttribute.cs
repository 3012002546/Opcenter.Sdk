using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents an attribute of an Equipment Type Property. The Equipment Type Property Attribute can be used
/// to enrich the information contained in the Equipment Type Property.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentTypePropertyAttribute : Entity<EquipmentTypePropertyAttribute>
{
    /// <summary>
    /// The natural identifier of the Equipment Type Property Attribute. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Equipment Type Property Attribute. Maximum length: 255
    /// </summary>
    public string? AttributeValue { get; set; }

    /// <summary>
    /// The list of attributes that are associated to the property.
    /// </summary>
    public EquipmentTypeProperty? EquipmentTypeProperty { get; set; }

    /// <summary>
    /// If true the property attribute value can be modified at runtime. Default: false
    /// </summary>
    public bool? Operational { get; set; }

    /// <summary>
    /// The type of the Equipment Type Property Attribute.
    /// </summary>
    public SupportedTypes? AttributeType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by EquipmentTypeProperty.
    /// </summary>
    public Guid? EquipmentTypeProperty_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentTypeProperty used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? EquipmentTypeProperty_IsDeleted { get; set; }
}
