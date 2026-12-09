using Opcenter.Sdk.OperationalData.Entitys.Types.PIMaterial_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Moves the entire or a partial quantity of an MTU from a specific source (Equipment or MTU) to a specific
/// destination Equipment, according to the Material Behavior of the source and destination:
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class IOMoveMaterialTrackingUnit
    : AppCommandBase<IOMoveMaterialTrackingUnit, IOMoveMaterialTrackingUnit.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IOMoveMaterialTrackingUnit(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IOMoveMaterialTrackingUnit.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="destinationEquipmentNId">
        /// The natural identifier of the Equipment that is the end point of the move operation. Maximum
        /// length: 255
        /// </param>
        public Request(string destinationEquipmentNId)
        {
            ArgumentNullException.ThrowIfNull(destinationEquipmentNId);

            DestinationEquipmentNId = destinationEquipmentNId;
        }

        /// <summary>
        /// Time (in UTC) when the operation has occurred.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment that is the start point of the move operation. Maximum
        /// length: 255
        /// </summary>
        public string? SourceEquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment that is the end point of the move operation. Maximum
        /// length: 255
        /// </summary>
        public string DestinationEquipmentNId { get; }

        /// <summary>
        /// The source quantity that has to be moved. If left empty, the entire quantity of the first MTU
        /// (FIFO)/ source MTU (MIXING) will be move.
        /// </summary>
        public decimal? SourceQuantity { get; init; }

        /// <summary>
        /// The identifier of the Unit of Measure used to optionally express the Source Quantity. Maximum
        /// length: 255
        /// </summary>
        public string? SourceUoMNId { get; init; }

        /// <summary>
        /// The natural identifier which can optionally specify the Material of the quantity transferred to
        /// destination. Maximum length: 255
        /// </summary>
        public string? SourceMaterialNId { get; init; }

        /// <summary>
        /// The revision of the Source Material. if only SourceMaterialNId is specified, the system will
        /// search for the Revision of that Material which is set as Current; if no Revision has been set as
        /// Current yet, the value of the Source Material will be discarded Maximum length: 128.
        /// </summary>
        public string? SourceMaterialRevision { get; init; }

        /// <summary>
        /// The quantity of Material that arrives at destination.
        /// </summary>
        public decimal? DestinationQuantity { get; init; }

        /// <summary>
        /// The identifier of the Unit of Measure used to optionally express the Destination Quantity. Maximum
        /// length: 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material that arrives at destination. Maximum length: 255
        /// </summary>
        public string? DestinationMaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material that arrives at destination. if only DestinationMaterialNId is
        /// specified, the system will search for the Revision of that Material which is set as Current; if no
        /// Revision has been set as Current yet, the value of the Destination Material will be discarded
        /// Maximum length: 128.
        /// </summary>
        public string? DestinationMaterialRevision { get; init; }

        /// <summary>
        /// The natural identifier of the Material Lot that arrives at destination. If the Material Lot does
        /// not exist in the system, the command creates it. Maximum length: 255
        /// </summary>
        public string? DestinationLotNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material Lot Template the command uses to create a new Material Lot
        /// when it does not exist in the system. Maximum length: 255
        /// </summary>
        public string? DestinationLotTemplateNId { get; init; }

        /// <summary>
        /// Contextual information about the source which generated the movement.
        /// </summary>
        public ActualMaterialContext? Source { get; init; }

        /// <summary>
        /// Contextual information about the target of the movement.
        /// </summary>
        public ActualMaterialContext? Destination { get; init; }

        /// <summary>
        /// Free fields that you can you use for developing custom logic.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? CustomFields { get; init; }

        /// <summary>
        /// Represents the reason why the operation has been executed. Maximum length: 512
        /// </summary>
        public string? ReasonCode { get; init; }

        /// <summary>
        /// The natural identifier of the MTU that has to be moved. Maximum length: 255
        /// </summary>
        public string? SourceMTUNId { get; init; }

        /// <summary>
        /// Additional information on the Move execution. This property is not used by the command and it is
        /// meant for integration purpose. In case a post action is implemented on this command, this
        /// additional information is passed in input to the post action. Maximum length: Max
        /// </summary>
        public string? Bag { get; init; }
    }
}
