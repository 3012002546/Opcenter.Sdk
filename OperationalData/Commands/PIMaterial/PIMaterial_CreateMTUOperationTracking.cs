using Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Creates a MTU Operation Tracking. The command checks:
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_CreateMTUOperationTracking
    : AppCommandBase<PIMaterial_CreateMTUOperationTracking, PIMaterial_CreateMTUOperationTracking.Request, PIMaterial_CreateMTUOperationTracking.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_CreateMTUOperationTracking(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_CreateMTUOperationTracking.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="operationType">
        /// The type of the operation. It is used to track manufacturing operations. Predefined values are:
        /// CreateIdentity, Create, Delete, Move and RemoveIdentity. Maximum length: 255
        /// </param>
        public Request(string operationType)
        {
            ArgumentNullException.ThrowIfNull(operationType);

            OperationType = operationType;
        }

        /// <summary>
        /// The type of the operation. It is used to track manufacturing operations. Predefined values are:
        /// CreateIdentity, Create, Delete, Move and RemoveIdentity. Maximum length: 255
        /// </summary>
        public string OperationType { get; }

        /// <summary>
        /// Time (in UTC) when the operation is started.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// Represents the reason why the operation has been executed. Maximum length: 512
        /// </summary>
        public string? ReasonCode { get; init; }

        /// <summary>
        /// The actor which has executed the operation. Maximum length: 255
        /// </summary>
        public string? User { get; init; }

        /// <summary>
        /// The natural identifier of the equipment where the operation starts. Maximum length: 255
        /// </summary>
        public string? SourceEquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the equipment where the operation ends. Maximum length: 255
        /// </summary>
        public string? DestinationEquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material that is assigned to the MTU when the operation execution
        /// starts. Maximum length: 255
        /// </summary>
        public string? SourceMaterialNId { get; init; }

        /// <summary>
        /// The name of the Material, which is assigned to the MTU when the operation execution starts.
        /// Maximum length: 255.
        /// </summary>
        public string? SourceMaterialName { get; init; }

        /// <summary>
        /// The revision of the Material, which is assigned to the MTU when the operation execution starts.
        /// Maximum length: 128.
        /// </summary>
        public string? SourceMaterialRevision { get; init; }

        /// <summary>
        /// The natural identifier of the Material Lot when the operation starts. Maximum length: 255
        /// </summary>
        public string? SourceLotNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material, which is assigned to the MTU, when the operation execution
        /// ends. Maximum length: 255
        /// </summary>
        public string? DestinationMaterialNId { get; init; }

        /// <summary>
        /// The name of the Material, which is assigned to the MTU, when the operation execution ends. Maximum
        /// length: 255.
        /// </summary>
        public string? DestinationMaterialName { get; init; }

        /// <summary>
        /// The revision of the Material, which is assigned to the MTU, when the operation execution ends.
        /// Maximum length: 128.
        /// </summary>
        public string? DestinationMaterialRevision { get; init; }

        /// <summary>
        /// The natural identifier of the Material Lot when the operation is completed. Maximum length: 255
        /// </summary>
        public string? DestinationLotNId { get; init; }

        /// <summary>
        /// The quantity of Material when the operation starts.
        /// </summary>
        public decimal? SourceQuantity { get; init; }

        /// <summary>
        /// The quantity of Material when the operation ends.
        /// </summary>
        public decimal? DestinationQuantity { get; init; }

        /// <summary>
        /// The identifier of the MTU when the operation starts.
        /// </summary>
        public Guid? SourceMTUId { get; init; }

        /// <summary>
        /// The natural identifier of the MTU when the operation starts. Maximum length: 255
        /// </summary>
        public string? SourceMTUNId { get; init; }

        /// <summary>
        /// The identifier of the MTU when the operation ends.
        /// </summary>
        public Guid? DestinationMTUId { get; init; }

        /// <summary>
        /// The natural identifier of the MTU when the operation ends. Maximum length: 255
        /// </summary>
        public string? DestinationMTUNId { get; init; }

        /// <summary>
        /// The natural identifier of the Unit of Measure when the operation starts. Maximum length: 255
        /// </summary>
        public string? SourceUoMNId { get; init; }

        /// <summary>
        /// The natural identifier of the Unit of Measure used when the operation ends. Maximum length: 255
        /// </summary>
        public string? DestinationUoMNId { get; init; }

        /// <summary>
        /// The natural identifier of the Order when the operation starts. Maximum length: 255
        /// </summary>
        public string? SourceOrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order when the operation starts. Maximum length: 255
        /// </summary>
        public string? SourceWorkOrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Operation when the operation starts. Maximum length: 255
        /// </summary>
        public string? SourceWorkOrderOperationNId { get; init; }

        /// <summary>
        /// Specifies the sequence number corresponding to the actual material setting when the operation
        /// starts.
        /// </summary>
        public int? SourceActualMaterialSequence { get; init; }

        /// <summary>
        /// The natural identifier of the Order when the operation ends. Maximum length: 255
        /// </summary>
        public string? DestinationOrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order when the operation ends. Maximum length: 255
        /// </summary>
        public string? DestinationWorkOrderNId { get; init; }

        /// <summary>
        /// The natural iIdentifier of the Work Order Operation when the operation ends. Maximum length: 255
        /// </summary>
        public string? DestinationWorkOrderOperationNId { get; init; }

        /// <summary>
        /// Specifies the sequence number corresponding to the actual material setting when the operation
        /// ends.
        /// </summary>
        public int? DestinationActualMaterialSequence { get; init; }

        /// <summary>
        /// The list of custom properties. This properties allow to enrich the information that are going to
        /// be traced when an operation is executed.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? Properties { get; init; }

        /// <summary>
        /// The list of errors and alerts that may have occurred during the execution of the manufacturing
        /// operation.
        /// </summary>
        public List<MTUTrackingInconsistencyParameterType>? MTUTrackingInconsistencies { get; init; }

        /// <summary>
        /// List of string values, containing the NId of the Source MTU Aggregate. In case of nested MTU
        /// Aggregates, it contains the NIds of all the MTU Aggregates, in the order they are nested.
        /// </summary>
        public List<string>? SourceMTUAggregate { get; init; }

        /// <summary>
        /// List of string values, containing the NId of the Destination MTU Aggregate. In case of nested MTU
        /// Aggregates, it contains the NIds of all the MTU Aggregates, in the order they are nested.
        /// </summary>
        public List<string>? DestinationMTUAggregate { get; init; }
    }

    /// <summary>
    /// The result returned by PIMaterial_CreateMTUOperationTracking.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the MTUOperationTracking that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
