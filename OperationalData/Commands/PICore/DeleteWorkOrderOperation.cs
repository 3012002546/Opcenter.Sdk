namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Deletes an existing Work Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteWorkOrderOperation
    : AppCommandBase<DeleteWorkOrderOperation, DeleteWorkOrderOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Operation to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Operation to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
