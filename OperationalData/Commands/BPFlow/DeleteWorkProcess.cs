namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Deletes an existing Work Process.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class DeleteWorkProcess
    : AppCommandBase<DeleteWorkProcess, DeleteWorkProcess.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkProcess(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkProcess.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the existing Work Process to delete.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the existing Work Process to delete.
        /// </summary>
        public Guid Id { get; }
    }
}
