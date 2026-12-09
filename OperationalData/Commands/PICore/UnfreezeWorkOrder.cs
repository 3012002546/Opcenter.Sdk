namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Removes the read-only setting from a Work Order by setting the attribute IsFrozen to False.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UnfreezeWorkOrder
    : AppCommandBase<UnfreezeWorkOrder, UnfreezeWorkOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeWorkOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeWorkOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order.
        /// </summary>
        public Guid Id { get; }
    }
}
