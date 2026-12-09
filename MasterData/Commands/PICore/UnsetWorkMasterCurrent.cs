namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Sets the Work Master to "not current".
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UnsetWorkMasterCurrent
    : AppCommandBase<UnsetWorkMasterCurrent, UnsetWorkMasterCurrent.Request, UnsetWorkMasterCurrent.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetWorkMasterCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetWorkMasterCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterId">
        /// The identifier of the Work Master.
        /// </param>
        public Request(Guid workMasterId)
        {
            WorkMasterId = workMasterId;
        }

        /// <summary>
        /// The identifier of the Work Master.
        /// </summary>
        public Guid WorkMasterId { get; }
    }

    /// <summary>
    /// The result returned by UnsetWorkMasterCurrent.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the Work Master.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
