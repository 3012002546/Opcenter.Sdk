using Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Lists of pieces of equipment/locations the MTU has passed through and relative stop time information.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class ComputeMTUPastLocations
    : AppCommandBase<ComputeMTUPastLocations, ComputeMTUPastLocations.Request, ComputeMTUPastLocations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ComputeMTUPastLocations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ComputeMTUPastLocations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUId">
        /// The identifier of the MTU.
        /// </param>
        public Request(Guid mTUId)
        {
            MTUId = mTUId;
        }

        /// <summary>
        /// The identifier of the MTU.
        /// </summary>
        public Guid MTUId { get; }
    }

    /// <summary>
    /// The result returned by ComputeMTUPastLocations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the pieces of equipment/locations the MTU has passed through and relative stop-time
        /// information.
        /// </summary>
        public List<MTUPastLocation>? MTUPastLocations { get; init; }
    }
}
