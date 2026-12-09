namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Applies the verb Delete to the Task list, firing the ActionOnTaskRequested event for each task instance in
/// the list.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class DeleteTasks
    : AppCommandBase<DeleteTasks, DeleteTasks.Request, DeleteTasks.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteTasks(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteTasks.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DeleteTasks.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedTaskIds output field.
        /// </summary>
        public List<Guid>? DeletedTaskIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedTaskIds output field.
        /// </summary>
        public List<Guid>? NotDeletedTaskIds { get; init; }
    }
}
