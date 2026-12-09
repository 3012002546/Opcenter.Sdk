using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.MAT_OP;

/// <summary>
/// Defines an Material Template Tracking Unit Aggregate Template Property.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialTrackingUnitAggregateTemplateProperty : Entity<MaterialTrackingUnitAggregateTemplateProperty>
{
    /// <summary>
    /// The natural key identifier of the Material Tracking Unit Aggregate Template Property. Maximum length:
    /// 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Material Tracking Unit Aggregate Template Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure of the property when it represents a quantity.
    /// Maximum length: 255
    /// </summary>
    public string? PropertyUoMNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public MaterialTrackingUnitAggregateTemplate? MaterialTrackingUnitAggregateTemplate { get; set; }

    /// <summary>
    /// The type of the Material Tracking Unit Aggregate Template Property.
    /// </summary>
    public SupportedTypes PropertyType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialTrackingUnitAggregateTemplate.
    /// </summary>
    public Guid? MaterialTrackingUnitAggregateTemplate_Id { get; set; }
}
