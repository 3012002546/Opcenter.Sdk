namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Applies the verb Suspend to the Task, firing the ActionOnTaskRequested event for each task instance in the
/// list.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class SuspendTasks
    : AppCommandBase<SuspendTasks, SuspendTasks.Request, SuspendTasks.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SuspendTasks(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SuspendTasks.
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
    /// The result returned by SuspendTasks.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter SuspendedTaskIds output field.
        /// </summary>
        public List<Guid>? SuspendedTaskIds { get; init; }

        /// <summary>
        /// The Opcenter NotSuspendedTaskIds output field.
        /// </summary>
        public List<Guid>? NotSuspendedTaskIds { get; init; }
    }
}
