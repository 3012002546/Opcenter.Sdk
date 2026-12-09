namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Updates Properties to a MaterialTrackingUnit.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialTrackingUnitProperties
    : AppCommandBase<UpdateMaterialTrackingUnitProperties, UpdateMaterialTrackingUnitProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialTrackingUnitProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialTrackingUnitProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitId">
        /// The primary key identifier of the MaterialTrackingUnit.
        /// </param>
        /// <param name="materialTrackingUnitProperties">
        /// The list of Properties to update.
        /// </param>
        public Request(
            Guid materialTrackingUnitId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> materialTrackingUnitProperties)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitProperties);

            MaterialTrackingUnitId = materialTrackingUnitId;
            MaterialTrackingUnitProperties = materialTrackingUnitProperties;
        }

        /// <summary>
        /// The primary key identifier of the MaterialTrackingUnit.
        /// </summary>
        public Guid MaterialTrackingUnitId { get; }

        /// <summary>
        /// The list of Properties to update.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> MaterialTrackingUnitProperties { get; }
    }
}
