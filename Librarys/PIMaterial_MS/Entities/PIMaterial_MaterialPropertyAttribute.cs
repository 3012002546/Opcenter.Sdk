using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.PIMaterial_MS.Entities;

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
    public global::Opcenter.Sdk.Librarys.MAT_MS.Entities.MaterialProperty? MaterialProperty { get; set; }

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

    /// <summary>
    /// The logical deletion value of the related MaterialProperty used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? MaterialProperty_IsDeleted { get; set; }
}
