namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Applies the verb Activate to the Task list, firing the ActionOnTaskRequested event for each task instance
/// in the list.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class ActivateTasks
    : AppCommandBase<ActivateTasks, ActivateTasks.Request, ActivateTasks.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ActivateTasks(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ActivateTasks.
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
    /// The result returned by ActivateTasks.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter ActivatedTaskIds output field.
        /// </summary>
        public List<Guid>? ActivatedTaskIds { get; init; }

        /// <summary>
        /// The Opcenter NotActivatedTaskIds output field.
        /// </summary>
        public List<Guid>? NotActivatedTaskIds { get; init; }
    }
}
