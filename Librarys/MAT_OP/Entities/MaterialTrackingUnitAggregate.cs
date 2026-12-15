using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// Defines a Material Tracking Unit Aggregate.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialTrackingUnitAggregate : Entity<MaterialTrackingUnitAggregate>
{
    private List<MaterialTrackingUnitAggregateFacet>? _facets;

    /// <summary>
    /// The natural identifier of the Material Tracking Unit Aggregate. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Material Tracking Unit Aggregate.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Material Tracking Unit Aggregate.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The status of the Material Tracking Unit Aggregate.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// The quantity of the Material Tracking Unit Aggregate.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The natural key identifier of the Material associated to the Material Tracking Unit Aggregate. Maximum
    /// length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material Tracking Unit Aggregate material (if null = Current) Maximum length: 255
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The unique identifier of the Material related to the Material Tracking Unit Aggregate. Maximum length:
    /// 384
    /// </summary>
    public string? MaterialUId { get; set; }

    /// <summary>
    /// The natural key identifier of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity MaterialTrackingUnitAggregate.
    /// </summary>
    public MaterialTrackingUnitAggregate? MaterialTrackingUnitAggregatePosition { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Tracking Unit Aggregate Template used to create the
    /// Material Tracking Unit Aggregate. The Default template is used whenever a template is not specified.
    /// Maximum length: 255
    /// </summary>
    public string? TemplateNId { get; set; }

    /// <summary>
    /// BatchId or SerialNumber of Material Tracking Unit Aggregate Maximum length: 255
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// CodeType of Material Tracking Unit Aggregate (allowed values are BatchId, SerialNumber)
    /// </summary>
    public global::Opcenter.Sdk.Librarys.MAT_OP.Reading.MTUCodeType? CodeType { get; set; }

    /// <summary>
    /// Equipment in which the Material Tracking Unit Aggregate currently is located. Maximum length: 255
    /// </summary>
    public string? CurrentLocation { get; set; }

    /// <summary>
    /// The Opcenter Properties field.
    /// </summary>
    [PublishedIn(OpcenterApps.Material)]
    public List<MaterialTrackingUnitAggregateProperty>? Properties { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialTrackingUnitAggregatePosition.
    /// </summary>
    public Guid? MaterialTrackingUnitAggregatePosition_Id { get; set; }

    /// <summary>
    /// The Opcenter MaterialTrackingUnitAggregates field.
    /// </summary>
    public List<MaterialTrackingUnitAggregate>? MaterialTrackingUnitAggregates { get; set; }

    /// <summary>
    /// The Opcenter MaterialTrackingUnits field.
    /// </summary>
    public List<MaterialTrackingUnit>? MaterialTrackingUnits { get; set; }

    /// <summary>
    /// The logical deletion value of the related MaterialTrackingUnitAggregate used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? MaterialTrackingUnitAggregatePosition_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this MaterialTrackingUnitAggregate. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.Material, OpcenterApps.PICore, OpcenterApps.Sampling)]
    public List<MaterialTrackingUnitAggregateFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<MaterialTrackingUnitAggregate>.Attach(this, value);
    }
}
