using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PITnT_OP.Entities;

/// <summary>
/// Represents a set of information on a Manufacturing Operation (that could be Move, Create Identity,
/// RemoveIdentity, Create, Delete) that involves one or more Material Tracking Units.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class MTUOperationTracking : Entity<MTUOperationTracking>
{
    /// <summary>
    /// Represents the reason why the operation has been executed. Maximum length: 512
    /// </summary>
    public string? ReasonCode { get; set; }

    /// <summary>
    /// The actor which has executed the operation. Maximum length: 255
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment where the operation execution starts. SourceEquipment and
    /// SourceLocation are mutually exclusive. Maximum length: 255
    /// </summary>
    public string? SourceEquipmentNId { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment where the operation execution ends. DestinationEquipment and
    /// DestinationLocation are mutually exclusive. Maximum length: 255
    /// </summary>
    public string? DestinationEquipmentNId { get; set; }

    /// <summary>
    /// The quantity of Material when the operation starts.
    /// </summary>
    public decimal? SourceQuantity { get; set; }

    /// <summary>
    /// The quantity of Material when the operation ends.
    /// </summary>
    public decimal? DestinationQuantity { get; set; }

    /// <summary>
    /// The primary identifier of the MTU when the operation starts.
    /// </summary>
    public Guid? SourceMTUId { get; set; }

    /// <summary>
    /// The natural identifier of the MTU when the operation ends. Maximum length: 255
    /// </summary>
    public string? SourceMTUNId { get; set; }

    /// <summary>
    /// The primary identifier of the MTU when the operation ends.
    /// </summary>
    public Guid? DestinationMTUId { get; set; }

    /// <summary>
    /// The natural identifier of the MTU when the operation ends. Maximum length: 255
    /// </summary>
    public string? DestinationMTUNId { get; set; }

    /// <summary>
    /// The Material when the operation starts.
    /// </summary>
    public MTUOperationMaterial? SourceMaterial { get; set; }

    /// <summary>
    /// The natural identifier of the Material Lot when the operation starts. Maximum length: 255
    /// </summary>
    public string? SourceLotNId { get; set; }

    /// <summary>
    /// The Material when the operation is completed.
    /// </summary>
    public MTUOperationMaterial? DestinationMaterial { get; set; }

    /// <summary>
    /// The natural identifier of the Material Lot when the operation ends. Maximum length: 255
    /// </summary>
    public string? DestinationLotNId { get; set; }

    /// <summary>
    /// The natural identifier of the Unit of Measure used in the initial Location/Equipment. Maximum length:
    /// 255
    /// </summary>
    public string? SourceUoMNId { get; set; }

    /// <summary>
    /// The natural identifier of the Unit of Measure used in the final Location/Equipment. Maximum length:
    /// 255
    /// </summary>
    public string? DestinationUoMNId { get; set; }

    /// <summary>
    /// The natural identifier of the Order when the operation starts. Maximum length: 255
    /// </summary>
    public string? SourceOrderNId { get; set; }

    /// <summary>
    /// The natural identifier of the Work Order when the operation starts. Maximum length: 255
    /// </summary>
    public string? SourceWorkOrderNId { get; set; }

    /// <summary>
    /// The natural identifier of the Work Order Operation when the operation starts. Maximum length: 255
    /// </summary>
    public string? SourceWorkOrderOperationNId { get; set; }

    /// <summary>
    /// Specifies the sequence number corresponding to the actual material setting when the operation starts.
    /// </summary>
    public int? SourceActualMaterialSequence { get; set; }

    /// <summary>
    /// The natural identifier of the Order when the operation ends. Maximum length: 255
    /// </summary>
    public string? DestinationOrderNId { get; set; }

    /// <summary>
    /// The natural identifier of the Work Order when the operation ends. Maximum length: 255
    /// </summary>
    public string? DestinationWorkOrderNId { get; set; }

    /// <summary>
    /// The natural identifier of the Work Order Operation when the operation ends. Maximum length: 255
    /// </summary>
    public string? DestinationWorkOrderOperationNId { get; set; }

    /// <summary>
    /// Specifies the sequence number corresponding to the actual material setting when the operation ends.
    /// </summary>
    public int? DestinationActualMaterialSequence { get; set; }

    /// <summary>
    /// The type of operation that is executed.
    /// </summary>
    public MTUOperationType? OperationType { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? SourceMTUAggregate { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? DestinationMTUAggregate { get; set; }

    /// <summary>
    /// Time (in UTC) when the operation was executed.
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// The Opcenter Properties field.
    /// </summary>
    public List<MTUOperationTrackingProperty>? Properties { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by SourceMaterial.
    /// </summary>
    public Guid? SourceMaterial_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by DestinationMaterial.
    /// </summary>
    public Guid? DestinationMaterial_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by OperationType.
    /// </summary>
    public Guid? OperationType_Id { get; set; }

    /// <summary>
    /// The Opcenter MTUTrackingInconsistencies field.
    /// </summary>
    public List<MTUTrackingInconsistency>? MTUTrackingInconsistencies { get; set; }

    /// <summary>
    /// The logical deletion value of the related MTUOperationMaterial used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? SourceMaterial_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related MTUOperationMaterial used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? DestinationMaterial_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related MTUOperationType used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? OperationType_IsDeleted { get; set; }
}
