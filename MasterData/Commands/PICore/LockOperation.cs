namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Locks an Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class LockOperation
    : AppCommandBase<LockOperation, LockOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LockOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LockOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Operation to be locked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Operation to be locked.
        /// </summary>
        public Guid Id { get; }
    }
}
