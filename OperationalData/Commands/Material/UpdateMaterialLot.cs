namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Updates one or more properties of a Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialLot
    : AppCommandBase<UpdateMaterialLot, UpdateMaterialLot.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialLot(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialLot.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Lot to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Material Lot. Use the special character "\u0091" to specify the
        /// identifier for the Numbering Pattern eg. "\u0091MyPatternName". Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Lot. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Material related to the Material Lot. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material related to the Material Lot. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The unique identifier of the Material related to the Material Lot. Maximum length: 384
        /// </summary>
        public string? MaterialUId { get; init; }

        /// <summary>
        /// The natural key identifier of the Status related to the Material Lot. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine to which the Status of the Material Lot belongs.
        /// Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The quantity of Material Lot.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }
    }
}
