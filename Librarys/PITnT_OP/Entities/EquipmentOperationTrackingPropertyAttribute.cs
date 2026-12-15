using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.PITnT_OP.Entities;

/// <summary>
/// Represents an Attribute of a tracked Equipment Property: an Attribute is used to provide information about
/// an Equipment Property.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class EquipmentOperationTrackingPropertyAttribute : Entity<EquipmentOperationTrackingPropertyAttribute>
{
    /// <summary>
    /// The tracked Equipment Property to which the Attribute is associated.
    /// </summary>
    public EquipmentOperationTrackingProperty? TrackedProperty { get; set; }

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
    public global::Opcenter.Sdk.Librarys.UDM_RF.SupportedTypes? AttributeType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TrackedProperty.
    /// </summary>
    public Guid? TrackedProperty_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentOperationTrackingProperty used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? TrackedProperty_IsDeleted { get; set; }
}
