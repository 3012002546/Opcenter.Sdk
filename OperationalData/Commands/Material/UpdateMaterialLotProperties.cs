namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Updates MaterialLot Properties to a MaterialLot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialLotProperties
    : AppCommandBase<UpdateMaterialLotProperties, UpdateMaterialLotProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialLotProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialLotProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialLotId">
        /// The primary key identifier of the MaterialLot.
        /// </param>
        /// <param name="materialLotProperties">
        /// The list of Properties to update.
        /// </param>
        public Request(
            Guid materialLotId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> materialLotProperties)
        {
            ArgumentNullException.ThrowIfNull(materialLotProperties);

            MaterialLotId = materialLotId;
            MaterialLotProperties = materialLotProperties;
        }

        /// <summary>
        /// The primary key identifier of the MaterialLot.
        /// </summary>
        public Guid MaterialLotId { get; }

        /// <summary>
        /// The list of Properties to update.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> MaterialLotProperties { get; }
    }
}
