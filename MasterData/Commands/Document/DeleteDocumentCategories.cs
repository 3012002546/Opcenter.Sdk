namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Deletes a list of existing DocumentCategories.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class DeleteDocumentCategories
    : AppCommandBase<DeleteDocumentCategories, DeleteDocumentCategories.Request, DeleteDocumentCategories.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteDocumentCategories(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteDocumentCategories.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// -
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// -
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteDocumentCategories.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
