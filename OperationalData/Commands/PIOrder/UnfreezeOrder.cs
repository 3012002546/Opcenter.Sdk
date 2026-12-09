namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Configures the Order to be editable or allows its deletion by setting the attribute IsFrozen to False. The
/// command verifies that an Order exists with the Id passed as argument. If not, it raises the error 10300.
/// When the command is successful, it triggers the event OrderUnfrozen.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class UnfreezeOrder
    : AppCommandBase<UnfreezeOrder, UnfreezeOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Order. The Order must exist.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Order. The Order must exist.
        /// </summary>
        public Guid Id { get; }
    }
}
