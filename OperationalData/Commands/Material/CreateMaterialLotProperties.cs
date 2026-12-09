namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Adds MaterialLot Properties to a MaterialLot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialLotProperties
    : AppCommandBase<CreateMaterialLotProperties, CreateMaterialLotProperties.Request, CreateMaterialLotProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialLotProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialLotProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialLotId">
        /// The primary key identifier of the Material Lot.
        /// </param>
        /// <param name="materialLotProperties">
        /// The list of Properties to add.
        /// </param>
        public Request(
            Guid materialLotId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> materialLotProperties)
        {
            ArgumentNullException.ThrowIfNull(materialLotProperties);

            MaterialLotId = materialLotId;
            MaterialLotProperties = materialLotProperties;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot.
        /// </summary>
        public Guid MaterialLotId { get; }

        /// <summary>
        /// The list of Properties to add.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> MaterialLotProperties { get; }
    }

    /// <summary>
    /// The result returned by CreateMaterialLotProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Material Lot Properties.
        /// </summary>
        public List<Guid>? MaterialLotPropertyIds { get; init; }
    }
}
