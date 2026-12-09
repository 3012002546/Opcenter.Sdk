namespace Opcenter.Sdk.MasterData.ReadingFunctions.Defect;

/// <summary>
/// Get attachments not yet assigned to any failure
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class GetAttachmentsNotAssignedToFailure
    : ReadingFunctionBase<GetAttachmentsNotAssignedToFailure, GetAttachmentsNotAssignedToFailure.Request, GetAttachmentsNotAssignedToFailure.Response>
{
    private GetAttachmentsNotAssignedToFailure()
    {
    }

    /// <summary>
    /// Input parameters for GetAttachmentsNotAssignedToFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="failureId">
        /// The primary key identifier of the failure
        /// </param>
        public Request(Guid failureId)
        {
            FailureId = failureId;
        }

        /// <summary>
        /// The primary key identifier of the failure
        /// </summary>
        public Guid FailureId { get; }
    }

    /// <summary>
    /// One record returned by GetAttachmentsNotAssignedToFailure.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The primary key identifier of the attachment
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural key identifier of the attachment Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of the attachment Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the attachment Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }
}
