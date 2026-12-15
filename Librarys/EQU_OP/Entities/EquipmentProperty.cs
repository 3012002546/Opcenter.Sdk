using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.EQU_OP.Entities;

/// <summary>
/// Represents a Property of a piece of Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentProperty : Entity<EquipmentProperty>
{
    /// <summary>
    /// The natural key identifier of the Equipment Property. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Equipment Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public Equipment? Equipment { get; set; }

    /// <summary>
    /// If true the property value can be modified. Default: false
    /// </summary>
    public bool? Operational { get; set; }

    /// <summary>
    /// The type of the Equipment Property.
    /// </summary>
    public SupportedTypes? PropertyType { get; set; }

    /// <summary>
    /// The Opcenter EquipmentPropertyAttributes field.
    /// </summary>
    public List<EquipmentPropertyAttribute>? EquipmentPropertyAttributes { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Equipment.
    /// </summary>
    public Guid? Equipment_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Equipment used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Equipment_IsDeleted { get; set; }
}
