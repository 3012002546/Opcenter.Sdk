namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Deletes an existing SubQualityAction
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class DeleteSubQualityAction
    : AppCommandBase<DeleteSubQualityAction, DeleteSubQualityAction.Request, DeleteSubQualityAction.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteSubQualityAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteSubQualityAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// List of primary key identifiers of SubQualityAction to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// List of primary key identifiers of SubQualityAction to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteSubQualityAction.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of SubQualityAction not deleted
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
