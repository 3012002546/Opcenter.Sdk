namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Updates Properties to a MaterialTrackingUnitAggregate.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialTrackingUnitAggregateProperties
    : AppCommandBase<UpdateMaterialTrackingUnitAggregateProperties, UpdateMaterialTrackingUnitAggregateProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialTrackingUnitAggregateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialTrackingUnitAggregateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitAggregateId">
        /// The primary key identifier of the MaterialTrackingUnitAggregate.
        /// </param>
        /// <param name="materialTrackingUnitAggregateProperties">
        /// The list of Properties to update.
        /// </param>
        public Request(
            Guid materialTrackingUnitAggregateId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> materialTrackingUnitAggregateProperties)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitAggregateProperties);

            MaterialTrackingUnitAggregateId = materialTrackingUnitAggregateId;
            MaterialTrackingUnitAggregateProperties = materialTrackingUnitAggregateProperties;
        }

        /// <summary>
        /// The primary key identifier of the MaterialTrackingUnitAggregate.
        /// </summary>
        public Guid MaterialTrackingUnitAggregateId { get; }

        /// <summary>
        /// The list of Properties to update.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> MaterialTrackingUnitAggregateProperties { get; }
    }
}
