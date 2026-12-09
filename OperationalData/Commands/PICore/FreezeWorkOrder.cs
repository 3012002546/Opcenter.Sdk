namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Configures a Work Order to read-only by setting the attribute IsFrozen to True.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class FreezeWorkOrder
    : AppCommandBase<FreezeWorkOrder, FreezeWorkOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeWorkOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeWorkOrder.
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
