namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Calls the CreateLinkDocument public command in the Document App.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class CreateLinkDocument
    : AppCommandBase<CreateLinkDocument, CreateLinkDocument.Request, CreateLinkDocument.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateLinkDocument(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateLinkDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// - Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// - Maximum length: 128.
        /// </param>
        /// <param name="localFile">
        /// -
        /// </param>
        /// <param name="linkedEntityId">
        /// -
        /// </param>
        public Request(
            string nId,
            string revision,
            Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType localFile,
            Guid linkedEntityId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);
            ArgumentNullException.ThrowIfNull(localFile);

            NId = nId;
            Revision = revision;
            LocalFile = localFile;
            LinkedEntityId = linkedEntityId;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// - Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// - Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// - Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.DocumentType? RepositoryType { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType? Icon { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType LocalFile { get; }

        /// <summary>
        /// -
        /// </summary>
        public List<string>? CategoryNIds { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid LinkedEntityId { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? LinkedEntityType { get; init; }
    }

    /// <summary>
    /// The result returned by CreateLinkDocument.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? DocumentEntityLinkId { get; init; }
    }
}
