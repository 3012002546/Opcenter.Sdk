namespace Opcenter.Sdk.MasterData.ReadingFunctions.Document;

/// <summary>
/// Gets the Categories not associated to the Document
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class GetCategoriesNotAssociatedToDocument
    : ReadingFunctionBase<GetCategoriesNotAssociatedToDocument, GetCategoriesNotAssociatedToDocument.Request, GetCategoriesNotAssociatedToDocument.Response>
{
    private GetCategoriesNotAssociatedToDocument()
    {
    }

    /// <summary>
    /// Input parameters for GetCategoriesNotAssociatedToDocument.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="documentId">
        /// -
        /// </param>
        public Request(Guid documentId)
        {
            DocumentId = documentId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid DocumentId { get; }
    }

    /// <summary>
    /// One record returned by GetCategoriesNotAssociatedToDocument.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: Max
        /// </summary>
        public string? DocumentCategoryNId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? DocumentCategoryName { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? DocumentCategoryDescription { get; init; }
    }
}
