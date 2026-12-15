using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents a property of the Equipment Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentConfigurationProperty : Entity<EquipmentConfigurationProperty>
{
    /// <summary>
    /// The natural key identifier of the Equipment Configuration Property. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// The Equipment Configuration to which the Property is associated.
    /// </summary>
    public EquipmentConfiguration? EquipmentConfiguration { get; set; }

    /// <summary>
    /// If true the property value can be modified at runtime. Default: false
    /// </summary>
    public bool? Operational { get; set; }

    /// <summary>
    /// The type of the Property.
    /// </summary>
    public SupportedTypes? PropertyType { get; set; }

    /// <summary>
    /// The Opcenter EquipmentConfigurationPropertyAttributes field.
    /// </summary>
    [PublishedIn(OpcenterApps.Equipment)]
    public List<EquipmentConfigurationPropertyAttribute>? EquipmentConfigurationPropertyAttributes { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by EquipmentConfiguration.
    /// </summary>
    public Guid? EquipmentConfiguration_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentConfiguration used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? EquipmentConfiguration_IsDeleted { get; set; }
}
