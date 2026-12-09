namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Resets task flow information in order to remove a Task from a Task Flow.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class RemoveTaskFromTaskFlow
    : AppCommandBase<RemoveTaskFromTaskFlow, RemoveTaskFromTaskFlow.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RemoveTaskFromTaskFlow(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RemoveTaskFromTaskFlow.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task to be removed from a Task Flow.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task to be removed from a Task Flow.
        /// </summary>
        public Guid Id { get; }
    }
}
