namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Removes the read-only setting from a Material Tracking Unit Aggregate by setting the attribute IsFrozen to
/// False.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UnfreezeMaterialTrackingUnitAggregate
    : AppCommandBase<UnfreezeMaterialTrackingUnitAggregate, UnfreezeMaterialTrackingUnitAggregate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeMaterialTrackingUnitAggregate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeMaterialTrackingUnitAggregate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </summary>
        public Guid Id { get; }
    }
}
