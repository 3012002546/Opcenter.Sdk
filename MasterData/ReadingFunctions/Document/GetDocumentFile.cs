namespace Opcenter.Sdk.MasterData.ReadingFunctions.Document;

/// <summary>
/// Gets the file associated to the Document entity.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class GetDocumentFile
    : ReadingFunctionBase<GetDocumentFile, GetDocumentFile.Request, GetDocumentFile.Response>
{
    private GetDocumentFile()
    {
    }

    /// <summary>
    /// Input parameters for GetDocumentFile.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="fileId">
        /// The unique identifier of the file.
        /// </param>
        public Request(Guid fileId)
        {
            FileId = fileId;
        }

        /// <summary>
        /// The unique identifier of the file.
        /// </summary>
        public Guid FileId { get; }

        /// <summary>
        /// The unique identifier of the icon.
        /// </summary>
        public Guid? IconId { get; init; }
    }

    /// <summary>
    /// One record returned by GetDocumentFile.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The File associated to the Document entity.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType? File { get; init; }

        /// <summary>
        /// The Icon associated to the Document entity.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType? Icon { get; init; }
    }
}
