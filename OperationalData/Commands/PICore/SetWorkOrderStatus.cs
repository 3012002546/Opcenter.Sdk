namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Sets the status of a Work Order, checking the validity of the transition.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class SetWorkOrderStatus
    : AppCommandBase<SetWorkOrderStatus, SetWorkOrderStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkOrderStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkOrderStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order.
        /// </param>
        /// <param name="verb">
        /// Defines the action that changes the Status of the Work Order. Maximum length: 255
        /// </param>
        public Request(Guid id, string verb)
        {
            ArgumentNullException.ThrowIfNull(verb);

            Id = id;
            Verb = verb;
        }

        /// <summary>
        /// The primary key identifier of the Work Order.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Defines the action that changes the Status of the Work Order. Maximum length: 255
        /// </summary>
        public string Verb { get; }
    }
}
