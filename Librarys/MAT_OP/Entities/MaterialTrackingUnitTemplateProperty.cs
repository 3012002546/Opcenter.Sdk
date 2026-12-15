using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// Defines an Material Template Tracking Unit Template Property.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialTrackingUnitTemplateProperty : Entity<MaterialTrackingUnitTemplateProperty>
{
    /// <summary>
    /// The natural key identifier of the Material Tracking Unit Template Property. Maximum length: 255 Part
    /// of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Material Tracking Unit Template Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public MaterialTrackingUnitTemplate? MaterialTrackingUnitTemplate { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure of the property when it represents a quantity.
    /// Maximum length: 255
    /// </summary>
    public string? PropertyUoMNId { get; set; }

    /// <summary>
    /// The type of the Material Tracking Unit Template Property.
    /// </summary>
    public SupportedTypes? PropertyType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialTrackingUnitTemplate.
    /// </summary>
    public Guid? MaterialTrackingUnitTemplate_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related MaterialTrackingUnitTemplate used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? MaterialTrackingUnitTemplate_IsDeleted { get; set; }
}
