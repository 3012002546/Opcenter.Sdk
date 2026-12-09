namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Adds Material Tracking Unit Template Properties to a Material Tracking Unit Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialTrackingUnitTemplateProperties
    : AppCommandBase<CreateMaterialTrackingUnitTemplateProperties, CreateMaterialTrackingUnitTemplateProperties.Request, CreateMaterialTrackingUnitTemplateProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialTrackingUnitTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialTrackingUnitTemplateProperties.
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
        /// The list of Properties to add.
        /// </param>
        public Request(
            Guid materialTrackingUnitTemplateId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> materialTrackingUnitTemplateProperties)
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
        /// The list of Properties to add.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> MaterialTrackingUnitTemplateProperties { get; }
    }

    /// <summary>
    /// The result returned by CreateMaterialTrackingUnitTemplateProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Material Tracking Unit Template Properties.
        /// </summary>
        public List<Guid>? MaterialTrackingUnitTemplatePropertiesId { get; init; }
    }
}
