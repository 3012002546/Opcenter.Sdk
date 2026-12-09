namespace Opcenter.Sdk.OperationalData.Entitys.PIInterop_OP;

/// <summary>
/// Represents a set of information to be sent to an external system.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public class InteroperabilityData : Entity<InteroperabilityData>
{
    /// <summary>
    /// The actor which has executed the action. Maximum length: 255
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// The type of action that must be traced and sent to an external system. Maximum length: 255
    /// </summary>
    public string? TransactionCode { get; set; }

    /// <summary>
    /// Represents the reason why the action has been executed. Maximum length: 255
    /// </summary>
    public string? ReasonCode { get; set; }

    /// <summary>
    /// The natural Identifier of an Order involved in the action. Maximum length: 255
    /// </summary>
    public string? SourceOrderNId { get; set; }

    /// <summary>
    /// The natural Identifier of a Work Order involved in the action. Maximum length: 255
    /// </summary>
    public string? SourceWorkOrderNId { get; set; }

    /// <summary>
    /// The natural Identifier of a Work Order Operation involved in the action. Maximum length: 255
    /// </summary>
    public string? SourceWorkOrderOperationNId { get; set; }

    /// <summary>
    /// Specifies the sequence number corresponding to the actual material setting.
    /// </summary>
    public int? SourceActualMaterialSequence { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment involved in the action. Maximum length: 255
    /// </summary>
    public string? SourceEquipmentNId { get; set; }

    /// <summary>
    /// The natural identifier of the Material involved in the action. Maximum length: 255
    /// </summary>
    public string? SourceMaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material involved in the action. If this field is empty, the current revision of
    /// the Source Material is used. Maximum length: 255
    /// </summary>
    public string? SourceMaterialRevision { get; set; }

    /// <summary>
    /// The natural identifier of the MTU involved in the action. Maximum length: 255
    /// </summary>
    public string? SourceMTUNId { get; set; }

    /// <summary>
    /// The quantity of Material involved in the action.
    /// </summary>
    public decimal? SourceQuantity { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure uses to express the SourceQuantity. Maximum length:
    /// 255
    /// </summary>
    public string? SourceUoMNId { get; set; }

    /// <summary>
    /// The natural identifier of the Lot involved in the action. Maximum length: 255
    /// </summary>
    public string? SourceLotNId { get; set; }

    /// <summary>
    /// The natural Identifier of an Order involved in the action. Maximum length: 255
    /// </summary>
    public string? DestinationOrderNId { get; set; }

    /// <summary>
    /// The natural Identifier of a Work Order involved in the action. Maximum length: 255
    /// </summary>
    public string? DestinationWorkOrderNId { get; set; }

    /// <summary>
    /// The natural Identifier of a Work Order Operation involved in the action. Maximum length: 255
    /// </summary>
    public string? DestinationWorkOrderOperationNId { get; set; }

    /// <summary>
    /// Specifies the sequence number corresponding to the actual material setting.
    /// </summary>
    public int? DestinationActualMaterialSequence { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment involved in the action. Maximum length: 255
    /// </summary>
    public string? DestinationEquipmentNId { get; set; }

    /// <summary>
    /// The natural identifier of the Material involved in the action. Maximum length: 255
    /// </summary>
    public string? DestinationMaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material involved in the action. If this field is empty, the current revision of
    /// the Destination Material is used. Maximum length: 255
    /// </summary>
    public string? DestinationMaterialRevision { get; set; }

    /// <summary>
    /// The natural identifier of the MTU involved in the action. Maximum length: 255
    /// </summary>
    public string? DestinationMTUNId { get; set; }

    /// <summary>
    /// The quantity of Material involved in the action.
    /// </summary>
    public decimal? DestinationQuantity { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure uses to express the DestinationQuantity. Maximum
    /// length: 255
    /// </summary>
    public string? DestinationUoMNId { get; set; }

    /// <summary>
    /// The natural identifier of the Lot involved in the action. Maximum length: 255
    /// </summary>
    public string? DestinationLotNId { get; set; }

    /// <summary>
    /// TRUE if action source data are sent to external system; FALSE otherwise. Default: false
    /// </summary>
    public bool? SentSource { get; set; }

    /// <summary>
    /// TRUE if action destination data are sent to external system; FALSE otherwise. Default: false
    /// </summary>
    public bool? SentDestination { get; set; }

    /// <summary>
    /// Time (in UTC) when the action source data are sent to external system.
    /// </summary>
    public DateTimeOffset? SentSourceTimestamp { get; set; }

    /// <summary>
    /// Time (in UTC) when the action destination data are sent to external system.
    /// </summary>
    public DateTimeOffset? SentDestinationTimestamp { get; set; }

    /// <summary>
    /// TRUE if one only artifact takes part to the action and its data must be sent to the external system;
    /// FALSE otherwise. Default: false
    /// </summary>
    public bool? SendOnlySource { get; set; }

    /// <summary>
    /// The Source Message Id saved from the message sent to external system Maximum length: 255
    /// </summary>
    public string? SourceMessageId { get; set; }

    /// <summary>
    /// The Destination Message Id saved from the message sent to external system Maximum length: 255
    /// </summary>
    public string? DestinationMessageId { get; set; }

    /// <summary>
    /// Time (in UTC) when the action is performed.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// The Opcenter Properties field.
    /// </summary>
    public List<InteroperabilityDataProperty>? Properties { get; set; }
}
