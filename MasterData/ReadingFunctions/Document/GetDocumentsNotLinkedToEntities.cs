namespace Opcenter.Sdk.MasterData.ReadingFunctions.Document;

/// <summary>
/// Gets the list of documents not linked to entities
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class GetDocumentsNotLinkedToEntities
    : ReadingFunctionBase<GetDocumentsNotLinkedToEntities, GetDocumentsNotLinkedToEntities.Request, GetDocumentsNotLinkedToEntities.Response>
{
    private GetDocumentsNotLinkedToEntities()
    {
    }

    /// <summary>
    /// Input parameters for GetDocumentsNotLinkedToEntities.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// One record returned by GetDocumentsNotLinkedToEntities.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? FileName { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? IconName { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsCurrent { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsLocked { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? IconId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? LocalFileId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.DocumentType? RepositoryType { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? MIMEType { get; init; }

        /// <summary>
        /// - Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }
    }
}
