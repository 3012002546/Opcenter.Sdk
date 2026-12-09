using Opcenter.Sdk.OperationalData.Entitys.Types.PIMaterial_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// This command registers the Movement which has involved the MTU specified as input of the command. A total
/// move is performed when the entire quantity of the MTU is moved from a piece of Equipment to another. If
/// you specify a Source Quantity which is greater than the actual Source MTU Quantity, the system will move
/// the Source MTU entirely and the missing Quantity will be provided at the destination. If the Destination
/// Equipment has either a FIFO or MIXING Material Behavior (without any content yet in terms of MTU) the move
/// operation results in changing the location of the MTU from one piece of Equipment to another. If the
/// Destination Equipment has a MIXING Material Behavior and already contains an MTU, the quantity of the
/// existing MTU is changed, adding the source quantity in accordance with the mixing action. The source MTU
/// is deleted. A partial move is performed when a partial quantity of the MTU, is moved from one piece of
/// Equipment to another. The Source MTU Quantity is updated by subtracting the partial Quantity, which must
/// be less than the total Quantity of the Source MTU. If the Destination Equipment, with either FIFO or
/// MIXING Behavior (in this case without any content yet in terms of MTU) the move operation results in
/// creating a new MTU inside the Destination location, with the same characteristicts as the Source MTU. If
/// the Destination Equipment has a MIXING Material Behavior and already contains an MTU, the quantity of the
/// existing MTU is changed, adding the quantity in accordance with the mixing action.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_MoveMTU
    : AppCommandBase<PIMaterial_MoveMTU, PIMaterial_MoveMTU.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_MoveMTU(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_MoveMTU.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUId">
        /// The identifier of the MTU that has to be moved.
        /// </param>
        public Request(Guid mTUId)
        {
            MTUId = mTUId;
        }

        /// <summary>
        /// The identifier of the MTU that has to be moved.
        /// </summary>
        public Guid MTUId { get; }

        /// <summary>
        /// Time (in UTC) when the operation has occurred.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment that is the destination of the move operation. Maximum
        /// length: 255
        /// </summary>
        public string? DestinationEquipmentNId { get; init; }

        /// <summary>
        /// The source quantity that has to be moved. If left empty, the entire quantity of the Source MTU
        /// will be move.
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
        /// Fields free for custom needs.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? CustomFields { get; init; }

        /// <summary>
        /// Represents the reason why the operation has been executed. Maximum length: 512
        /// </summary>
        public string? ReasonCode { get; init; }
    }
}
