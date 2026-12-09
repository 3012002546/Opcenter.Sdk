namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Sets the specified Work Master to current, if you want to recommend it for the creation of Work Orders
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class SetWorkMasterCurrent
    : AppCommandBase<SetWorkMasterCurrent, SetWorkMasterCurrent.Request, SetWorkMasterCurrent.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkMasterCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkMasterCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterId">
        /// The identifier of the Work Master that has to be set to current.
        /// </param>
        public Request(Guid workMasterId)
        {
            WorkMasterId = workMasterId;
        }

        /// <summary>
        /// The identifier of the Work Master that has to be set to current.
        /// </summary>
        public Guid WorkMasterId { get; }
    }

    /// <summary>
    /// The result returned by SetWorkMasterCurrent.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the Work Master that has to be set to current.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
