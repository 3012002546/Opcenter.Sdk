using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.PIMaterial_MS;

/// <summary>
/// Defines the Attributes related to a Material Property.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public class PIMaterial_MaterialPropertyAttribute : Entity<PIMaterial_MaterialPropertyAttribute>
{
    /// <summary>
    /// The natural key identifier of the Material Property Attribute. Default: "NId" Maximum length: 255 Part
    /// of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.MAT_MS.MaterialProperty? MaterialProperty { get; set; }

    /// <summary>
    /// The value of the Material Property Attribute. Maximum length: 512
    /// </summary>
    public string? AttributeValue { get; set; }

    /// <summary>
    /// The type of the Material Property Attribute.
    /// </summary>
    public SupportedTypes AttributeType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialProperty.
    /// </summary>
    public Guid? MaterialProperty_Id { get; set; }
}
