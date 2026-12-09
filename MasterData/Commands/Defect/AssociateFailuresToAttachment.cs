namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Associate one or more failures to specified attachment
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class AssociateFailuresToAttachment
    : AppCommandBase<AssociateFailuresToAttachment, AssociateFailuresToAttachment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateFailuresToAttachment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateFailuresToAttachment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="failureIds">
        /// List of primary key identifiers of the Failures to associate to the Attachment
        /// </param>
        /// <param name="attachmentId">
        /// The primary key identifier of the Attachment
        /// </param>
        public Request(List<Guid> failureIds, Guid attachmentId)
        {
            ArgumentNullException.ThrowIfNull(failureIds);

            FailureIds = failureIds;
            AttachmentId = attachmentId;
        }

        /// <summary>
        /// List of primary key identifiers of the Failures to associate to the Attachment
        /// </summary>
        public List<Guid> FailureIds { get; }

        /// <summary>
        /// The primary key identifier of the Attachment
        /// </summary>
        public Guid AttachmentId { get; }
    }
}
