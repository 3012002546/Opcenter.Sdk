namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Locks an existing Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class LockProcessDefinition
    : AppCommandBase<LockProcessDefinition, LockProcessDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LockProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LockProcessDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition to be locked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition to be locked.
        /// </summary>
        public Guid Id { get; }
    }
}
