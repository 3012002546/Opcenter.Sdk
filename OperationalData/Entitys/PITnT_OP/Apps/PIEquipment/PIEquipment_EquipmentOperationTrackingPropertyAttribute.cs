using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.PITnT_OP.Apps.PIEquipment;

/// <summary>
/// Represents an attribute of a tracked Equipment Property: it has been used to enrich the information
/// contained in the Equipment Property.
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public class PIEquipment_EquipmentOperationTrackingPropertyAttribute : Entity<PIEquipment_EquipmentOperationTrackingPropertyAttribute>
{
    /// <summary>
    /// The tracked Equipment Property to which the Attribute is associated.
    /// </summary>
    public PIEquipment_EquipmentOperationTrackingProperty? TrackedProperty { get; set; }

    /// <summary>
    /// The natural key identifier of the tracked Equipment Property Attribute. Maximum length: 255 Part of
    /// the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Value of the tracked Property Attribute. Maximum length: 255
    /// </summary>
    public string? AttributeValue { get; set; }

    /// <summary>
    /// If true, the Value of the Equipment Property Attribute. Default: false
    /// </summary>
    public bool? Operational { get; set; }

    /// <summary>
    /// The Type of the tracked Property Attribute.
    /// </summary>
    public SupportedTypes AttributeType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TrackedProperty.
    /// </summary>
    public Guid? TrackedProperty_Id { get; set; }
}
