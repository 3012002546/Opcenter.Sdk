namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Loads a Material Tracking Unit Aggregate into a given Material Tracking Unit Aggregate.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class LoadMaterialTrackingUnitAggregateToMaterialTrackingUnitAggregate
    : AppCommandBase<LoadMaterialTrackingUnitAggregateToMaterialTrackingUnitAggregate, LoadMaterialTrackingUnitAggregateToMaterialTrackingUnitAggregate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LoadMaterialTrackingUnitAggregateToMaterialTrackingUnitAggregate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LoadMaterialTrackingUnitAggregateToMaterialTrackingUnitAggregate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </param>
        /// <param name="materialTrackingUnitAggregateId">
        /// The primary key identifier of the Material Tracking Unit Aggregate to load into.
        /// </param>
        public Request(Guid id, Guid materialTrackingUnitAggregateId)
        {
            Id = id;
            MaterialTrackingUnitAggregateId = materialTrackingUnitAggregateId;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate to load into.
        /// </summary>
        public Guid MaterialTrackingUnitAggregateId { get; }
    }
}
