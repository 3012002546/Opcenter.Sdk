namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Marks a list of Material Tracking Unit Aggregates for cleaning. The command also searches for any Material
/// Tracking Unit associated with any of the provided Material Tracking Unit Aggregate, and calls the
/// MarkForCleaningMaterialTrackingUnits command upon them. If other Material Tracking Unit Aggregates are
/// associated with any of those set as input of the command, the
/// MarkForCleaningMaterialTrackingUnitAggregates command is recursively called upon them.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class MarkForCleaningMaterialTrackingUnitAggregates
    : AppCommandBase<MarkForCleaningMaterialTrackingUnitAggregates, MarkForCleaningMaterialTrackingUnitAggregates.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MarkForCleaningMaterialTrackingUnitAggregates(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MarkForCleaningMaterialTrackingUnitAggregates.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitAggregateIds">
        /// List of primary key identifiers of the Material Tracking Unit Aggregates.
        /// </param>
        public Request(List<Guid> materialTrackingUnitAggregateIds)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitAggregateIds);

            MaterialTrackingUnitAggregateIds = materialTrackingUnitAggregateIds;
        }

        /// <summary>
        /// List of primary key identifiers of the Material Tracking Unit Aggregates.
        /// </summary>
        public List<Guid> MaterialTrackingUnitAggregateIds { get; }
    }
}
