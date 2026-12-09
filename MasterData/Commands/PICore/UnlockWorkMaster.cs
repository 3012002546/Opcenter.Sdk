namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Unlocks a specific Work Master.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UnlockWorkMaster
    : AppCommandBase<UnlockWorkMaster, UnlockWorkMaster.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnlockWorkMaster(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnlockWorkMaster.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Work Master to be unlocked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the Work Master to be unlocked.
        /// </summary>
        public Guid Id { get; }
    }
}
