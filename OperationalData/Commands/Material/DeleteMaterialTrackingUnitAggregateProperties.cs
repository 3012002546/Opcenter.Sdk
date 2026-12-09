namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Deletes Properties from a MaterialTrackingUnitAggregate.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DeleteMaterialTrackingUnitAggregateProperties
    : AppCommandBase<DeleteMaterialTrackingUnitAggregateProperties, DeleteMaterialTrackingUnitAggregateProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialTrackingUnitAggregateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialTrackingUnitAggregateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitAggregateId">
        /// The primary key identifier of the MaterialTrackingUnitAggregate.
        /// </param>
        /// <param name="propertyIds">
        /// List of primary key identifiers of the properties to delete from MaterialTrackingUnitAggregate.
        /// </param>
        public Request(Guid materialTrackingUnitAggregateId, List<Guid> propertyIds)
        {
            ArgumentNullException.ThrowIfNull(propertyIds);

            MaterialTrackingUnitAggregateId = materialTrackingUnitAggregateId;
            PropertyIds = propertyIds;
        }

        /// <summary>
        /// The primary key identifier of the MaterialTrackingUnitAggregate.
        /// </summary>
        public Guid MaterialTrackingUnitAggregateId { get; }

        /// <summary>
        /// List of primary key identifiers of the properties to delete from MaterialTrackingUnitAggregate.
        /// </summary>
        public List<Guid> PropertyIds { get; }
    }
}
