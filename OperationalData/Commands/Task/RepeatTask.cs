namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Repeats a Task, copying its values and adding 1 to the iteration number of the copy.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class RepeatTask
    : AppCommandBase<RepeatTask, RepeatTask.Request, RepeatTask.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RepeatTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RepeatTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task to be repeated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task to be repeated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The unique identifier of the chain in which the command was called.
        /// </summary>
        public Guid? ChainId { get; init; }
    }

    /// <summary>
    /// The result returned by RepeatTask.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid? TaskId { get; init; }
    }
}
