using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents an attribute of an Equipment Configuration Property. The Equipment Configuration Property
/// Attribute can be used to enrich the information contained in the Equipment Configuration Property.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentConfigurationPropertyAttribute : Entity<EquipmentConfigurationPropertyAttribute>
{
    /// <summary>
    /// The natural identifier of the Equipment Configuration Property Attribute. Maximum length: 255 Part of
    /// the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Equipment Configuration Property Attribute. Maximum length: 255
    /// </summary>
    public string? AttributeValue { get; set; }

    /// <summary>
    /// The Equipment Configuration Property to which the Attribute is added.
    /// </summary>
    public EquipmentConfigurationProperty? EquipmentConfigurationProperty { get; set; }

    /// <summary>
    /// If true the property attribute value can be modified at runtime. Default: false
    /// </summary>
    public bool? Operational { get; set; }

    /// <summary>
    /// The type of the Equipment Configuration Property Attribute.
    /// </summary>
    public SupportedTypes? AttributeType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by EquipmentConfigurationProperty.
    /// </summary>
    public Guid? EquipmentConfigurationProperty_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentConfigurationProperty used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? EquipmentConfigurationProperty_IsDeleted { get; set; }
}
