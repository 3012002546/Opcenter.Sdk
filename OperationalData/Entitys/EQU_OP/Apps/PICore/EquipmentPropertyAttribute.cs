using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.EQU_OP.Apps.PICore;

/// <summary>
/// Represents an attribute of an Equipment Property: it can be used to enrich the information contained in
/// the Equipment Property.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class EquipmentPropertyAttribute : Entity<EquipmentPropertyAttribute>
{
    /// <summary>
    /// The natural key identifier of the Equipment Property Attribute. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Property Attribute. Maximum length: 255
    /// </summary>
    public string? AttributeValue { get; set; }

    /// <summary>
    /// The Equipment Property to which the Attribute is associated.
    /// </summary>
    public EquipmentProperty? EquipmentProperty { get; set; }

    /// <summary>
    /// If true the property attribute value can be modified. Default: false
    /// </summary>
    public bool? Operational { get; set; }

    /// <summary>
    /// The type of the Property Attribute.
    /// </summary>
    public SupportedTypes AttributeType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by EquipmentProperty.
    /// </summary>
    public Guid? EquipmentProperty_Id { get; set; }
}
