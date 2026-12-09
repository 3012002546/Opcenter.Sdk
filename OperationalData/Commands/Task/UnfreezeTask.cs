namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Removes the read-only setting from a Task by setting the attribute IsFrozen to False.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class UnfreezeTask
    : AppCommandBase<UnfreezeTask, UnfreezeTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid Id { get; }
    }
}
