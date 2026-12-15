using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.PITnT_OP.Entities;

/// <summary>
/// Represents a Property of a tracked Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class EquipmentOperationTrackingProperty : Entity<EquipmentOperationTrackingProperty>
{
    /// <summary>
    /// A navigation property to access the related tracked Equipment.
    /// </summary>
    public EquipmentOperationTracking? TrackedEquipment { get; set; }

    /// <summary>
    /// The natural key identifier of the tracked Equipment Property. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Value of the tracked Equipment Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// If true, the Value of the Equipment Property can be modified. Default: false
    /// </summary>
    public bool? Operational { get; set; }

    /// <summary>
    /// The Type of the tracked Equipment Property.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.SupportedTypes? PropertyType { get; set; }

    /// <summary>
    /// The Opcenter Attributes field.
    /// </summary>
    public List<EquipmentOperationTrackingPropertyAttribute>? Attributes { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TrackedEquipment.
    /// </summary>
    public Guid? TrackedEquipment_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentOperationTracking used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? TrackedEquipment_IsDeleted { get; set; }
}
