namespace Opcenter.Sdk.MasterData.ReadingFunctions.Defect;

/// <summary>
/// Get failures not binded to specificed attachment
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class GetFailuresNotBindedToAttachment
    : ReadingFunctionBase<GetFailuresNotBindedToAttachment, GetFailuresNotBindedToAttachment.Request, GetFailuresNotBindedToAttachment.Response>
{
    private GetFailuresNotBindedToAttachment()
    {
    }

    /// <summary>
    /// Input parameters for GetFailuresNotBindedToAttachment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="attachmentId">
        /// The primary key identifier of the attachment
        /// </param>
        public Request(Guid attachmentId)
        {
            AttachmentId = attachmentId;
        }

        /// <summary>
        /// The primary key identifier of the attachment
        /// </summary>
        public Guid AttachmentId { get; }
    }

    /// <summary>
    /// One record returned by GetFailuresNotBindedToAttachment.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The primary key identifier of the Failure
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural key identifier of the Failure Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of the failure Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Failure. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }
    }
}
