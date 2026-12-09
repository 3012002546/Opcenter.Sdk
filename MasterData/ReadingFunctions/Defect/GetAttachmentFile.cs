namespace Opcenter.Sdk.MasterData.ReadingFunctions.Defect;

/// <summary>
/// Get attachment file
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class GetAttachmentFile
    : ReadingFunctionBase<GetAttachmentFile, GetAttachmentFile.Request, GetAttachmentFile.Response>
{
    private GetAttachmentFile()
    {
    }

    /// <summary>
    /// Input parameters for GetAttachmentFile.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="fileId">
        /// The primary key identifier of the attachment.
        /// </param>
        public Request(Guid fileId)
        {
            FileId = fileId;
        }

        /// <summary>
        /// The primary key identifier of the attachment.
        /// </summary>
        public Guid FileId { get; }

        /// <summary>
        /// The primary key identifier of the icon.
        /// </summary>
        public Guid? IconId { get; init; }
    }

    /// <summary>
    /// One record returned by GetAttachmentFile.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// File data type
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DEF_MS.Contracts.FileType? File { get; init; }

        /// <summary>
        /// Icon data type
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DEF_MS.Contracts.FileType? Icon { get; init; }
    }
}
