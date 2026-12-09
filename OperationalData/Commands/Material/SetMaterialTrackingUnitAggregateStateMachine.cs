namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets a new State Machine to a MaterialTrackingUnitAggregate.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialTrackingUnitAggregateStateMachine
    : AppCommandBase<SetMaterialTrackingUnitAggregateStateMachine, SetMaterialTrackingUnitAggregateStateMachine.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialTrackingUnitAggregateStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialTrackingUnitAggregateStateMachine.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the MaterialTrackingUnitAggregate.
        /// </param>
        /// <param name="stateMachineNId">
        /// The natural key identifier of the State Machine used in the MaterialTrackingUnitAggregate. Maximum
        /// length: 255
        /// </param>
        public Request(Guid id, string stateMachineNId)
        {
            ArgumentNullException.ThrowIfNull(stateMachineNId);

            Id = id;
            StateMachineNId = stateMachineNId;
        }

        /// <summary>
        /// The primary key identifier of the MaterialTrackingUnitAggregate.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the State Machine used in the MaterialTrackingUnitAggregate. Maximum
        /// length: 255
        /// </summary>
        public string StateMachineNId { get; }

        /// <summary>
        /// The natural key identifier of the Status related to the MaterialTrackingUnitAggregate. Maximum
        /// length: 255
        /// </summary>
        public string? StatusNId { get; init; }
    }
}
