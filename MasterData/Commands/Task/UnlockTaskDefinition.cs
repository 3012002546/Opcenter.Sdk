namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Unlocks a Task Definition.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class UnlockTaskDefinition
    : AppCommandBase<UnlockTaskDefinition, UnlockTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnlockTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnlockTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Definition to be unlocked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Definition to be unlocked.
        /// </summary>
        public Guid Id { get; }
    }
}
