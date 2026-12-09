namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Deletes an existing Task.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class DeleteTask
    : AppCommandBase<DeleteTask, DeleteTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
