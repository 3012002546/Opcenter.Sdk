namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Lock a Failure
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class LockFailure
    : AppCommandBase<LockFailure, LockFailure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LockFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LockFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Failure to lock
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Failure to lock
        /// </summary>
        public Guid Id { get; }
    }
}
