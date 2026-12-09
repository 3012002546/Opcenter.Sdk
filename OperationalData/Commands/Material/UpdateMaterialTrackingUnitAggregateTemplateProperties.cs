namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Updates Material Tracking Unit Template Properties to a Material Tracking Unit Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialTrackingUnitAggregateTemplateProperties
    : AppCommandBase<UpdateMaterialTrackingUnitAggregateTemplateProperties, UpdateMaterialTrackingUnitAggregateTemplateProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialTrackingUnitAggregateTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialTrackingUnitAggregateTemplateProperties.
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
        /// The list of Properties to update.
        /// </param>
        public Request(
            Guid materialTrackingUnitAggregateTemplateId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> materialTrackingUnitAggregateTemplateProperties)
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
        /// The list of Properties to update.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> MaterialTrackingUnitAggregateTemplateProperties { get; }
    }
}
