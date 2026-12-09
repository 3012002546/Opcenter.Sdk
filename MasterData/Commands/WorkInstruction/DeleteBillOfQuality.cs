namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Deletes Bill of Quality.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteBillOfQuality
    : AppCommandBase<DeleteBillOfQuality, DeleteBillOfQuality.Request, DeleteBillOfQuality.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteBillOfQuality(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteBillOfQuality.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// Identifiers to be deleted of BillOfQuality.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// Identifiers to be deleted of BillOfQuality.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteBillOfQuality.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Bill of Quality that was not deleted.
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
