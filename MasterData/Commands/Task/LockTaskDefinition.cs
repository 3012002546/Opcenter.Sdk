namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Locks a Task Definition.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class LockTaskDefinition
    : AppCommandBase<LockTaskDefinition, LockTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LockTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LockTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Definition to be locked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Definition to be locked.
        /// </summary>
        public Guid Id { get; }
    }
}
