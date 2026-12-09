namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Unlock a Failure
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class UnlockFailure
    : AppCommandBase<UnlockFailure, UnlockFailure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnlockFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnlockFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Failure to unlock
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Failure to unlock
        /// </summary>
        public Guid Id { get; }
    }
}
