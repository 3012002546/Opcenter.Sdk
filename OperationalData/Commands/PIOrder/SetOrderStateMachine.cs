namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Sets a new State Machine to a Order.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class SetOrderStateMachine
    : AppCommandBase<SetOrderStateMachine, SetOrderStateMachine.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetOrderStateMachine(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetOrderStateMachine.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="orderId">
        /// The primary kay identifier of the Order.
        /// </param>
        /// <param name="stateMachineNId">
        /// The natural key identifier of the State Machine used in the Order. Maximum length: 255
        /// </param>
        public Request(Guid orderId, string stateMachineNId)
        {
            ArgumentNullException.ThrowIfNull(stateMachineNId);

            OrderId = orderId;
            StateMachineNId = stateMachineNId;
        }

        /// <summary>
        /// The primary kay identifier of the Order.
        /// </summary>
        public Guid OrderId { get; }

        /// <summary>
        /// The natural key identifier of the State Machine used in the Order. Maximum length: 255
        /// </summary>
        public string StateMachineNId { get; }
    }
}
