namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Removes a Material from an MTU.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_RemoveIdentity
    : AppCommandBase<PIMaterial_RemoveIdentity, PIMaterial_RemoveIdentity.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_RemoveIdentity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_RemoveIdentity.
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

        /// <summary>
        /// Time (in UTC) when the operation occurs.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }
    }
}
