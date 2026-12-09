namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Creates a new Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class CreateDocument
    : AppCommandBase<CreateDocument, CreateDocument.Request, CreateDocument.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateDocument(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Document. Maximum length: 255
        /// </param>
        /// <param name="repositoryType">
        /// The repositoty type of the Document.
        /// </param>
        public Request(string nId, global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.DocumentType repositoryType)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
            RepositoryType = repositoryType;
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
        /// The repositoty type of the Document.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.DocumentType RepositoryType { get; }

        /// <summary>
        /// An icon representing the extension of the file or a thumbnail.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType? Icon { get; init; }

        /// <summary>
        /// The file of the Document stored in the file store.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType? LocalFile { get; init; }

        /// <summary>
        /// The list of the natural key identifier of the Category.
        /// </summary>
        public List<string>? CategoryNIds { get; init; }
    }

    /// <summary>
    /// The result returned by CreateDocument.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Document.
        /// </summary>
        public Guid? DocumentId { get; init; }
    }
}
