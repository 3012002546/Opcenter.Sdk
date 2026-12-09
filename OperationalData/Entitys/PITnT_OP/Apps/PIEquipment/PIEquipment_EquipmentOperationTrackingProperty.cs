using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.PITnT_OP.Apps.PIEquipment;

/// <summary>
/// Represents a Property of a tracked Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public class PIEquipment_EquipmentOperationTrackingProperty : Entity<PIEquipment_EquipmentOperationTrackingProperty>
{
    /// <summary>
    /// A navigation property to access the related tracked Equipment.
    /// </summary>
    public PIEquipment_EquipmentOperationTracking? TrackedEquipment { get; set; }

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
    public SupportedTypes PropertyType { get; set; }

    /// <summary>
    /// The Opcenter Attributes field.
    /// </summary>
    public List<PIEquipment_EquipmentOperationTrackingPropertyAttribute>? Attributes { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TrackedEquipment.
    /// </summary>
    public Guid? TrackedEquipment_Id { get; set; }
}
