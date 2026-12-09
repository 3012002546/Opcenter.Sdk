namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Deletes Properties from a MaterialTrackingUnit.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DeleteMaterialTrackingUnitProperties
    : AppCommandBase<DeleteMaterialTrackingUnitProperties, DeleteMaterialTrackingUnitProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialTrackingUnitProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialTrackingUnitProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitId">
        /// The primary key identifier of the MaterialTrackingUnit.
        /// </param>
        /// <param name="propertyIds">
        /// List of primary key identifiers of the properties to delete from MaterialTrackingUnit.
        /// </param>
        public Request(Guid materialTrackingUnitId, List<Guid> propertyIds)
        {
            ArgumentNullException.ThrowIfNull(propertyIds);

            MaterialTrackingUnitId = materialTrackingUnitId;
            PropertyIds = propertyIds;
        }

        /// <summary>
        /// The primary key identifier of the MaterialTrackingUnit.
        /// </summary>
        public Guid MaterialTrackingUnitId { get; }

        /// <summary>
        /// List of primary key identifiers of the properties to delete from MaterialTrackingUnit.
        /// </summary>
        public List<Guid> PropertyIds { get; }
    }
}
