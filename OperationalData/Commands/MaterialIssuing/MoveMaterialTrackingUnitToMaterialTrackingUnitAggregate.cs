namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Moves a Material Tracking Unit to the given Material Tracking Unit Aggregate.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class MoveMaterialTrackingUnitToMaterialTrackingUnitAggregate
    : AppCommandBase<MoveMaterialTrackingUnitToMaterialTrackingUnitAggregate, MoveMaterialTrackingUnitToMaterialTrackingUnitAggregate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MoveMaterialTrackingUnitToMaterialTrackingUnitAggregate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MoveMaterialTrackingUnitToMaterialTrackingUnitAggregate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit.
        /// </param>
        /// <param name="materialTrackingUnitAggregateId">
        /// The primary key identifier of the Material Tracking Unit Aggregate to move the Material Tracking
        /// Unit to.
        /// </param>
        public Request(Guid id, Guid materialTrackingUnitAggregateId)
        {
            Id = id;
            MaterialTrackingUnitAggregateId = materialTrackingUnitAggregateId;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate to move the Material Tracking
        /// Unit to.
        /// </summary>
        public Guid MaterialTrackingUnitAggregateId { get; }
    }
}
