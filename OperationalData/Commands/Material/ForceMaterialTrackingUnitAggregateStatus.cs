namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets the status of a Material Tracking Unit Aggregate, without checking the validity of the transition.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class ForceMaterialTrackingUnitAggregateStatus
    : AppCommandBase<ForceMaterialTrackingUnitAggregateStatus, ForceMaterialTrackingUnitAggregateStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ForceMaterialTrackingUnitAggregateStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ForceMaterialTrackingUnitAggregateStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </param>
        /// <param name="statusNId">
        /// The natural key identifier of the new Status to be assigned to the Material Tracking Unit
        /// Aggregate. Maximum length: 255
        /// </param>
        public Request(Guid id, string statusNId)
        {
            ArgumentNullException.ThrowIfNull(statusNId);

            Id = id;
            StatusNId = statusNId;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the new Status to be assigned to the Material Tracking Unit
        /// Aggregate. Maximum length: 255
        /// </summary>
        public string StatusNId { get; }
    }
}
