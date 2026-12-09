namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Deletes an existing Order. Verifies that the Order exists and is not frozen. If frozen, it raizes the
/// error 11202.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class DeleteOrder
    : AppCommandBase<DeleteOrder, DeleteOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Order to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Order to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
