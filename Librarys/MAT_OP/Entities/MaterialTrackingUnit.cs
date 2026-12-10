using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// Defines a Material Tracking Unit.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialTrackingUnit : Entity<MaterialTrackingUnit>
{
    /// <summary>
    /// The natural key identifier of the Material Tracking Unit. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Material Tracking Unit.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Material Tracking Unit.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The status of the Material Tracking Unit.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// The natural key identifier of the Material associated to the Material Tracking Unit. Maximum length:
    /// 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material Tracking Unit material (if null = Current) Maximum length: 255
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The unique identifier of the Material related to the Material Lot. Maximum length: 384
    /// </summary>
    public string? MaterialUId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public MaterialLot? MaterialLot { get; set; }

    /// <summary>
    /// The quantity of the Material Tracking Unit.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The natural key identifier of the Equipment associated to the Material Tracking Unit. Maximum length:
    /// 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity MaterialTrackingUnitAggregate.
    /// </summary>
    public MaterialTrackingUnitAggregate? MaterialTrackingUnitAggregate { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Tracking Unit Template used to create the Material Tracking
    /// Unit. The Default template is used whenever a template is not specified. Maximum length: 255
    /// </summary>
    public string? TemplateNId { get; set; }

    /// <summary>
    /// BatchId or SerialNumber of Material Tracking Unit Maximum length: 255
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// CodeType of Material Tracking Unit (allowed values are BatchId, SerialNumber)
    /// </summary>
    public global::Opcenter.Sdk.Librarys.MAT_OP.Reading.MTUCodeType? CodeType { get; set; }

    /// <summary>
    /// Equipment in which the Material Tracking Unit currently is located. Maximum length: 255
    /// </summary>
    public string? CurrentLocation { get; set; }

    /// <summary>
    /// The Opcenter Properties field.
    /// </summary>
    [PublishedIn(OpcenterApps.Material)]
    public List<MaterialTrackingUnitProperty>? Properties { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialLot.
    /// </summary>
    public Guid? MaterialLot_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialTrackingUnitAggregate.
    /// </summary>
    public Guid? MaterialTrackingUnitAggregate_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related MaterialLot used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? MaterialLot_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related MaterialTrackingUnitAggregate used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? MaterialTrackingUnitAggregate_IsDeleted { get; set; }
}
