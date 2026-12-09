namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Updates Material Tracking Unit Template Properties to a Material Tracking Unit Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialTrackingUnitTemplateProperties
    : AppCommandBase<UpdateMaterialTrackingUnitTemplateProperties, UpdateMaterialTrackingUnitTemplateProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialTrackingUnitTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialTrackingUnitTemplateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitTemplateId">
        /// The primary key identifier of the Material Tracking Unit Template.
        /// </param>
        /// <param name="materialTrackingUnitTemplateProperties">
        /// The list of Properties to update.
        /// </param>
        public Request(
            Guid materialTrackingUnitTemplateId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> materialTrackingUnitTemplateProperties)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitTemplateProperties);

            MaterialTrackingUnitTemplateId = materialTrackingUnitTemplateId;
            MaterialTrackingUnitTemplateProperties = materialTrackingUnitTemplateProperties;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Template.
        /// </summary>
        public Guid MaterialTrackingUnitTemplateId { get; }

        /// <summary>
        /// The list of Properties to update.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> MaterialTrackingUnitTemplateProperties { get; }
    }
}
