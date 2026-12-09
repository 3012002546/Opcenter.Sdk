namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Applies the verb Pause to the Task, firing the ActionOnTaskRequested event for each task instance in the
/// list.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class PauseTasks
    : AppCommandBase<PauseTasks, PauseTasks.Request, PauseTasks.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PauseTasks(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PauseTasks.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }

        /// <summary>
        /// The Opcenter User input field. Maximum length: 255.
        /// </summary>
        public string? User { get; init; }
    }

    /// <summary>
    /// The result returned by PauseTasks.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter PausedTaskIds output field.
        /// </summary>
        public List<Guid>? PausedTaskIds { get; init; }

        /// <summary>
        /// The Opcenter NotPausedTaskIds output field.
        /// </summary>
        public List<Guid>? NotPausedTaskIds { get; init; }
    }
}
