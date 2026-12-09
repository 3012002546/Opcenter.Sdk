namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Links an Entity to the Document. If the DocumentRevision property is not specified, the
/// GetDocumentsLinkedToEntity ReadingFunction retrieves the Current version of the Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class LinkDocument
    : AppCommandBase<LinkDocument, LinkDocument.Request, LinkDocument.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LinkDocument(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LinkDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="documentNId">
        /// The natural key identifier of the Document. Maximum length: 255
        /// </param>
        /// <param name="linkedEntityId">
        /// The Id of the Linked Entity.
        /// </param>
        /// <param name="linkedEntityType">
        /// The type of the Linked Entity. Maximum length: 255
        /// </param>
        public Request(string documentNId, Guid linkedEntityId, string linkedEntityType)
        {
            ArgumentNullException.ThrowIfNull(documentNId);
            ArgumentNullException.ThrowIfNull(linkedEntityType);

            DocumentNId = documentNId;
            LinkedEntityId = linkedEntityId;
            LinkedEntityType = linkedEntityType;
        }

        /// <summary>
        /// The natural key identifier of the Document. Maximum length: 255
        /// </summary>
        public string DocumentNId { get; }

        /// <summary>
        /// The revision of the Document. Maximum length: 255
        /// </summary>
        public string? DocumentRevision { get; init; }

        /// <summary>
        /// The Id of the Linked Entity.
        /// </summary>
        public Guid LinkedEntityId { get; }

        /// <summary>
        /// The type of the Linked Entity. Maximum length: 255
        /// </summary>
        public string LinkedEntityType { get; }
    }

    /// <summary>
    /// The result returned by LinkDocument.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new DocumentEntityLink.
        /// </summary>
        public Guid? DocumentEntityLinkId { get; init; }
    }
}
