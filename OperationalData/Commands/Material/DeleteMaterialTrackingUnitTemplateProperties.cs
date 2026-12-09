namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Deletes Material Tracking Unit Template Properties from a Material Tracking Unit Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DeleteMaterialTrackingUnitTemplateProperties
    : AppCommandBase<DeleteMaterialTrackingUnitTemplateProperties, DeleteMaterialTrackingUnitTemplateProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialTrackingUnitTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialTrackingUnitTemplateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitTemplateId">
        /// The primary key identifier of the MaterialTrackingUnitTemplate.
        /// </param>
        /// <param name="propertyIds">
        /// List of primary key identifiers of the properties to delete from Material Tracking Unit Template.
        /// </param>
        public Request(Guid materialTrackingUnitTemplateId, List<Guid> propertyIds)
        {
            ArgumentNullException.ThrowIfNull(propertyIds);

            MaterialTrackingUnitTemplateId = materialTrackingUnitTemplateId;
            PropertyIds = propertyIds;
        }

        /// <summary>
        /// The primary key identifier of the MaterialTrackingUnitTemplate.
        /// </summary>
        public Guid MaterialTrackingUnitTemplateId { get; }

        /// <summary>
        /// List of primary key identifiers of the properties to delete from Material Tracking Unit Template.
        /// </summary>
        public List<Guid> PropertyIds { get; }
    }
}
