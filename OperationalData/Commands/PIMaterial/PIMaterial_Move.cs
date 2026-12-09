using Opcenter.Sdk.OperationalData.Entitys.Types.PIMaterial_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// This command registers a single Movement which has happened in the system, involving one single Source MTU
/// specified by MTUId input field. If no source exists in the system, MTUId can be left empty: for tracing
/// purposes it is still possible to specify the SourceEquipmentNId value, but in this case no algorithm will
/// be executed to retrieve a possible MTU from the specified source (use the MoveMTUFromSource command for
/// this particular behavior instead). Use the DestinationEquipmentNId input field to set the natural
/// identifier of the piece of Equipment that is the end point of the move operation. How the Equipment has
/// been configured will ultimately affect how the MTU will move forward during the process execution:
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_Move
    : AppCommandBase<PIMaterial_Move, PIMaterial_Move.Request, PIMaterial_Move.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_Move(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_Move.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique key identifier of the MTU that must be moved.
        /// </summary>
        public Guid? MTUId { get; init; }

        /// <summary>
        /// Time (in UTC) when the operation has occurred.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// The natural identifier of the source equipment. Maximum length: 255
        /// </summary>
        public string? SourceEquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the destination equipment. Maximum length: 255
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
        /// The quantity that must arrive at destination.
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
        /// The natural identifier of the Material Lot at destination. If the Material Lot does not exist in
        /// the system, the command creates it. Maximum length: 255
        /// </summary>
        public string? DestinationLotNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material Lot Template the command uses to create a new Material Lot
        /// when it does not exist in the system. Maximum length: 255
        /// </summary>
        public string? DestinationLotTemplateNId { get; init; }

        /// <summary>
        /// The list of inconsistencies generated by the move execution.
        /// </summary>
        public List<MTUInconsistencyParameterType>? InconsistencyList { get; init; }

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

    /// <summary>
    /// The result returned by PIMaterial_Move.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the MTU recorded as destination of the movement.
        /// </summary>
        public Guid? DestinationMTUId { get; init; }
    }
}
