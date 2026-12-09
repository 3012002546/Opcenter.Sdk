namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Creates a new Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class CreateExternalDocument
    : AppCommandBase<CreateExternalDocument, CreateExternalDocument.Request, CreateExternalDocument.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateExternalDocument(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateExternalDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Document. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Document. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Document. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Document. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The revision of the Document. Maximum length: 128.
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// An icon representing the extension of the file or a thumbnail.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType? Icon { get; init; }

        /// <summary>
        /// The list of the natural key identifier of the Category.
        /// </summary>
        public List<string>? CategoryNIds { get; init; }

        /// <summary>
        /// TC EWI Url Maximum length: Max
        /// </summary>
        public string? Url { get; init; }

        /// <summary>
        /// URLSource
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.UrlSourceEnum? UrlSource { get; init; }
    }

    /// <summary>
    /// The result returned by CreateExternalDocument.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Document.
        /// </summary>
        public Guid? DocumentId { get; init; }
    }
}
