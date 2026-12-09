namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Adds Properties to a MaterialTrackingUnitAggregate.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialTrackingUnitAggregateProperties
    : AppCommandBase<CreateMaterialTrackingUnitAggregateProperties, CreateMaterialTrackingUnitAggregateProperties.Request, CreateMaterialTrackingUnitAggregateProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialTrackingUnitAggregateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialTrackingUnitAggregateProperties.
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
        /// The list of Properties to add.
        /// </param>
        public Request(
            Guid materialTrackingUnitAggregateId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> materialTrackingUnitAggregateProperties)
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
        /// The list of Properties to add.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> MaterialTrackingUnitAggregateProperties { get; }
    }

    /// <summary>
    /// The result returned by CreateMaterialTrackingUnitAggregateProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added MaterialTrackingUnitAggregate Properties.
        /// </summary>
        public List<Guid>? MaterialTrackingUnitAggregatePropertyIds { get; init; }
    }
}
