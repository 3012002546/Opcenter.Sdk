namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Deletes an existing Runtime Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteRuntimeChrRepresentation
    : AppCommandBase<DeleteRuntimeChrRepresentation, DeleteRuntimeChrRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteRuntimeChrRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteRuntimeChrRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="runtimeChrReprContainerId">
        /// The primary key identifier of the Runtime Characteristic Representation container.
        /// </param>
        /// <param name="runtimeChrReprIds">
        /// List of primary key identifiers of the Runtime Characteristic Representations to delete from
        /// Runtime Characteristic Representation container.
        /// </param>
        public Request(Guid runtimeChrReprContainerId, List<Guid> runtimeChrReprIds)
        {
            ArgumentNullException.ThrowIfNull(runtimeChrReprIds);

            RuntimeChrReprContainerId = runtimeChrReprContainerId;
            RuntimeChrReprIds = runtimeChrReprIds;
        }

        /// <summary>
        /// The primary key identifier of the Runtime Characteristic Representation container.
        /// </summary>
        public Guid RuntimeChrReprContainerId { get; }

        /// <summary>
        /// List of primary key identifiers of the Runtime Characteristic Representations to delete from
        /// Runtime Characteristic Representation container.
        /// </summary>
        public List<Guid> RuntimeChrReprIds { get; }
    }
}
