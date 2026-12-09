namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// This command updates the status of an Order. The event OrderStatusChanged is fired only if the property
/// DoRaiseEvent of the transition passed as argument is equal to true.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class SetOrderStatus
    : AppCommandBase<SetOrderStatus, SetOrderStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetOrderStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetOrderStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="orderId">
        /// The key identifier of the Order. The Order, Order status and Order State Machine must exist and
        /// the Order must not be frozen.
        /// </param>
        /// <param name="verb">
        /// Defines the action to change the Status of the Order. The transition to apply must be valid
        /// (source status and transition state machine must match order current status and order state
        /// machine) Maximum length: 255
        /// </param>
        public Request(Guid orderId, string verb)
        {
            ArgumentNullException.ThrowIfNull(verb);

            OrderId = orderId;
            Verb = verb;
        }

        /// <summary>
        /// The key identifier of the Order. The Order, Order status and Order State Machine must exist and
        /// the Order must not be frozen.
        /// </summary>
        public Guid OrderId { get; }

        /// <summary>
        /// Defines the action to change the Status of the Order. The transition to apply must be valid
        /// (source status and transition state machine must match order current status and order state
        /// machine) Maximum length: 255
        /// </summary>
        public string Verb { get; }
    }
}
