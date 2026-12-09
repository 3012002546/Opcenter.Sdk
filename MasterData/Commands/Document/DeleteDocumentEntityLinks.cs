namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// DeleteDocumentEntityLinks
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class DeleteDocumentEntityLinks
    : AppCommandBase<DeleteDocumentEntityLinks, DeleteDocumentEntityLinks.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteDocumentEntityLinks(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteDocumentEntityLinks.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="linkedEntityId">
        /// -
        /// </param>
        public Request(Guid linkedEntityId)
        {
            LinkedEntityId = linkedEntityId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid LinkedEntityId { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? LinkedEntityType { get; init; }
    }
}
