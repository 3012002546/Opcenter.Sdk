namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Calls the CreateLinkExternalDocument public command in the Document App.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class CreateLinkExternalDocument
    : AppCommandBase<CreateLinkExternalDocument, CreateLinkExternalDocument.Request, CreateLinkExternalDocument.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateLinkExternalDocument(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateLinkExternalDocument.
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
        /// <param name="linkedEntityId">
        /// -
        /// </param>
        public Request(string nId, string revision, Guid linkedEntityId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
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
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType? Icon { get; init; }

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

        /// <summary>
        /// URLSource
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.UrlSourceEnum? UrlSource { get; init; }

        /// <summary>
        /// TCEWIUrl Maximum length: Max
        /// </summary>
        public string? Url { get; init; }
    }

    /// <summary>
    /// The result returned by CreateLinkExternalDocument.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? DocumentEntityLinkId { get; init; }
    }
}
