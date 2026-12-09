namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// Configures a Task to read-only by setting the attribute IsFrozen to True.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class FreezeTask
    : AppCommandBase<FreezeTask, FreezeTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeTask.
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
