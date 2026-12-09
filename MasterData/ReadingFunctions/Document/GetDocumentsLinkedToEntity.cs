namespace Opcenter.Sdk.MasterData.ReadingFunctions.Document;

/// <summary>
/// Gets the list of documents linked to a specific entity. It will be retrieved the Current Version of the
/// Document if during the LinkDocument operation the flag "Use Current Version" has been selected, otherwise
/// it will retrieved the specific Revision.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class GetDocumentsLinkedToEntity
    : ReadingFunctionBase<GetDocumentsLinkedToEntity, GetDocumentsLinkedToEntity.Request, GetDocumentsLinkedToEntity.Response>
{
    private GetDocumentsLinkedToEntity()
    {
    }

    /// <summary>
    /// Input parameters for GetDocumentsLinkedToEntity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="entityId">
        /// -
        /// </param>
        public Request(Guid entityId)
        {
            EntityId = entityId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid EntityId { get; }
    }

    /// <summary>
    /// One record returned by GetDocumentsLinkedToEntity.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// - Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// - Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? MIMEType { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? IconId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.DocumentType? RepositoryType { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? LocalFileId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? FileName { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? IconName { get; init; }

        /// <summary>
        /// The Id of the Link between a Entity and the Document.
        /// </summary>
        public Guid? EntityLinkId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Category { get; init; }
    }
}
