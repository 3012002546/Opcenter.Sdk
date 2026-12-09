namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets the status of a Material Tracking Unit Aggregate, checking the validity of the transition.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialTrackingUnitAggregateStatus
    : AppCommandBase<SetMaterialTrackingUnitAggregateStatus, SetMaterialTrackingUnitAggregateStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialTrackingUnitAggregateStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialTrackingUnitAggregateStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </param>
        /// <param name="verb">
        /// Defines the action to change the Status of the Material Tracking Unit Aggregate. Maximum length:
        /// 255
        /// </param>
        public Request(Guid id, string verb)
        {
            ArgumentNullException.ThrowIfNull(verb);

            Id = id;
            Verb = verb;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Defines the action to change the Status of the Material Tracking Unit Aggregate. Maximum length:
        /// 255
        /// </summary>
        public string Verb { get; }
    }
}
