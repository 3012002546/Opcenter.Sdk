namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Deletes an Inspection Operation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteInspectionOperation
    : AppCommandBase<DeleteInspectionOperation, DeleteInspectionOperation.Request, DeleteInspectionOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteInspectionOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteInspectionOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// Identifiers of the Inspection Operations to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// Identifiers of the Inspection Operations to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteInspectionOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Inspection Operations that were not deleted.
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
