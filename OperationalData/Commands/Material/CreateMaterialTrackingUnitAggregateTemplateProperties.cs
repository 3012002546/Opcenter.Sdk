namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Adds Material Tracking Unit Template Properties to a Material Tracking Unit Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialTrackingUnitAggregateTemplateProperties
    : AppCommandBase<CreateMaterialTrackingUnitAggregateTemplateProperties, CreateMaterialTrackingUnitAggregateTemplateProperties.Request, CreateMaterialTrackingUnitAggregateTemplateProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialTrackingUnitAggregateTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialTrackingUnitAggregateTemplateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitAggregateTemplateId">
        /// The primary key identifier of the Material Tracking Unit Aggregate Template.
        /// </param>
        /// <param name="materialTrackingUnitAggregateTemplateProperties">
        /// The list of Properties to add.
        /// </param>
        public Request(
            Guid materialTrackingUnitAggregateTemplateId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> materialTrackingUnitAggregateTemplateProperties)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitAggregateTemplateProperties);

            MaterialTrackingUnitAggregateTemplateId = materialTrackingUnitAggregateTemplateId;
            MaterialTrackingUnitAggregateTemplateProperties = materialTrackingUnitAggregateTemplateProperties;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate Template.
        /// </summary>
        public Guid MaterialTrackingUnitAggregateTemplateId { get; }

        /// <summary>
        /// The list of Properties to add.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> MaterialTrackingUnitAggregateTemplateProperties { get; }
    }

    /// <summary>
    /// The result returned by CreateMaterialTrackingUnitAggregateTemplateProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Material Tracking Unit Aggregate Properties.
        /// </summary>
        public List<Guid>? MaterialTrackingUnitAggregateTemplatePropertiesId { get; init; }
    }
}
