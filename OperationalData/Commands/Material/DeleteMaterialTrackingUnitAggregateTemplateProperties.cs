namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Deletes Material Tracking Unit Template Properties from a Material Tracking Unit Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DeleteMaterialTrackingUnitAggregateTemplateProperties
    : AppCommandBase<DeleteMaterialTrackingUnitAggregateTemplateProperties, DeleteMaterialTrackingUnitAggregateTemplateProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialTrackingUnitAggregateTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialTrackingUnitAggregateTemplateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitAggregateTemplateId">
        /// The primary key identifier of the MaterialTrackingUnitAggregateTemplate.
        /// </param>
        /// <param name="propertyIds">
        /// List of primary key identifiers of the properties to delete from Material Tracking Unit Aggregate
        /// Template.
        /// </param>
        public Request(Guid materialTrackingUnitAggregateTemplateId, List<Guid> propertyIds)
        {
            ArgumentNullException.ThrowIfNull(propertyIds);

            MaterialTrackingUnitAggregateTemplateId = materialTrackingUnitAggregateTemplateId;
            PropertyIds = propertyIds;
        }

        /// <summary>
        /// The primary key identifier of the MaterialTrackingUnitAggregateTemplate.
        /// </summary>
        public Guid MaterialTrackingUnitAggregateTemplateId { get; }

        /// <summary>
        /// List of primary key identifiers of the properties to delete from Material Tracking Unit Aggregate
        /// Template.
        /// </summary>
        public List<Guid> PropertyIds { get; }
    }
}
