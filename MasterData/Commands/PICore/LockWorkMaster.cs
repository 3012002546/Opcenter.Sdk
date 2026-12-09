namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Locks a specific Work Master. This means that the Work Master is configured as read-only , so that it
/// cannot be edited or deleted.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class LockWorkMaster
    : AppCommandBase<LockWorkMaster, LockWorkMaster.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LockWorkMaster(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LockWorkMaster.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Work Master to be locked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the Work Master to be locked.
        /// </summary>
        public Guid Id { get; }
    }
}
