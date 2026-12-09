namespace Opcenter.Sdk.MasterData.ReadingFunctions.Document;

/// <summary>
/// Get the document categories associated to a document repository
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class GetDocumentCategoriesDetailsAssociatedToDocument
    : ReadingFunctionBase<GetDocumentCategoriesDetailsAssociatedToDocument, GetDocumentCategoriesDetailsAssociatedToDocument.Request, GetDocumentCategoriesDetailsAssociatedToDocument.Response>
{
    private GetDocumentCategoriesDetailsAssociatedToDocument()
    {
    }

    /// <summary>
    /// Input parameters for GetDocumentCategoriesDetailsAssociatedToDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="documentId">
        /// The Id of Document repository
        /// </param>
        public Request(Guid documentId)
        {
            DocumentId = documentId;
        }

        /// <summary>
        /// The Id of Document repository
        /// </summary>
        public Guid DocumentId { get; }
    }

    /// <summary>
    /// One record returned by GetDocumentCategoriesDetailsAssociatedToDocument.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? DocumentCategoryName { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? DocumentCategoryDescription { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? Id { get; init; }
    }
}
