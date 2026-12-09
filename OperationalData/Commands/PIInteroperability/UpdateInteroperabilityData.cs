namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Updates the values of one or more parameters of an InteroperabilityData entity.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class UpdateInteroperabilityData
    : AppCommandBase<UpdateInteroperabilityData, UpdateInteroperabilityData.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateInteroperabilityData(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateInteroperabilityData.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the InteroperabilityData entity.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the InteroperabilityData entity.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The actor which has executed the action. Maximum length: 255
        /// </summary>
        public string? User { get; init; }

        /// <summary>
        /// The type of the action that must be traced and sent to an external system. Maximum length: 255
        /// </summary>
        public string? TransactionCode { get; init; }

        /// <summary>
        /// Represents the reason why the action has been executed. Maximum length: 255
        /// </summary>
        public string? ReasonCode { get; init; }

        /// <summary>
        /// The natural Identifier of an Order involved in the action. Maximum length: 255
        /// </summary>
        public string? SourceOrderNId { get; init; }

        /// <summary>
        /// The natural Identifier of a Work Order involved in the action. Maximum length: 255
        /// </summary>
        public string? SourceWorkOrderNId { get; init; }

        /// <summary>
        /// The natural Identifier of a Work Order Operation involved in the action. Maximum length: 255
        /// </summary>
        public string? SourceWorkOrderOperationNId { get; init; }

        /// <summary>
        /// Specifies the sequence number corresponding to the actual material setting.
        /// </summary>
        public int? SourceActualMaterialSequence { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment involved in the action. Maximum length: 255
        /// </summary>
        public string? SourceEquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material involved in the action. Maximum length: 255
        /// </summary>
        public string? SourceMaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material involved in the action. If this field is empty, the current revision
        /// of the Source Material is used. Maximum length: 255
        /// </summary>
        public string? SourceMaterialRevision { get; init; }

        /// <summary>
        /// The natural identifier of the MTU involved in the action. Maximum length: 255
        /// </summary>
        public string? SourceMTUNId { get; init; }

        /// <summary>
        /// The quantity of Material involved in the action.
        /// </summary>
        public decimal? SourceQuantity { get; init; }

        /// <summary>
        /// The natural key identifier of the Unit of Measure uses to express the SourceQuantity. Maximum
        /// length: 255
        /// </summary>
        public string? SourceUoMNId { get; init; }

        /// <summary>
        /// The natural identifier of the Lot involved in the action. Maximum length: 255
        /// </summary>
        public string? SourceLotNId { get; init; }

        /// <summary>
        /// The natural Identifier of an Order involved in the action. Maximum length: 255
        /// </summary>
        public string? DestinationOrderNId { get; init; }

        /// <summary>
        /// The natural Identifier of a Work Order involved in the action. Maximum length: 255
        /// </summary>
        public string? DestinationWorkOrderNId { get; init; }

        /// <summary>
        /// The natural Identifier of a Work Order Operation involved in the action. Maximum length: 255
        /// </summary>
        public string? DestinationWorkOrderOperationNId { get; init; }

        /// <summary>
        /// Specifies the sequence number corresponding to the actual material setting.
        /// </summary>
        public int? DestinationActualMaterialSequence { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment involved in the action. Maximum length: 255
        /// </summary>
        public string? DestinationEquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material involved in the action. Maximum length: 255
        /// </summary>
        public string? DestinationMaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material involved in the action. If this field is empty, the current revision
        /// of the Destination Material is used. Maximum length: 255
        /// </summary>
        public string? DestinationMaterialRevision { get; init; }

        /// <summary>
        /// The natural identifier of the MTU involved in the action. Maximum length: 255
        /// </summary>
        public string? DestinationMTUNId { get; init; }

        /// <summary>
        /// The quantity of Material involved in the action.
        /// </summary>
        public decimal? DestinationQuantity { get; init; }

        /// <summary>
        /// The natural key identifier of the Unit of Measure uses to express the DestinationQuantity. Maximum
        /// length: 255
        /// </summary>
        public string? DestinationUoMNId { get; init; }

        /// <summary>
        /// The natural identifier of the Lot involved in the action. Maximum length: 255
        /// </summary>
        public string? DestinationLotNId { get; init; }

        /// <summary>
        /// Time (in UTC) when the action is performed.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// TRUE if action source data are sent to external system; FALSE otherwise.
        /// </summary>
        public bool? SentSource { get; init; }

        /// <summary>
        /// TRUE if action destination data are sent to external system; FALSE otherwise.
        /// </summary>
        public bool? SentDestination { get; init; }

        /// <summary>
        /// TRUE if one only artifact takes part to the action and its data must be sent to the external
        /// system; FALSE otherwise.
        /// </summary>
        public bool? SendOnlySource { get; init; }

        /// <summary>
        /// Time (in UTC) when the action source data are sent to external system.
        /// </summary>
        public DateTimeOffset? SentSourceTimestamp { get; init; }

        /// <summary>
        /// Time (in UTC) when the action destination data are sent to external system.
        /// </summary>
        public DateTimeOffset? SentDestinationTimestamp { get; init; }
    }
}
