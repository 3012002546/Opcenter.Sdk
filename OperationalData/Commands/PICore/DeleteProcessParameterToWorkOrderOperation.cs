namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Deletes a process parameter from a Work Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteProcessParameterToWorkOrderOperation
    : AppCommandBase<DeleteProcessParameterToWorkOrderOperation, DeleteProcessParameterToWorkOrderOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteProcessParameterToWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteProcessParameterToWorkOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the process parameter of the Work Order Operation that has to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the process parameter of the Work Order Operation that has to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
