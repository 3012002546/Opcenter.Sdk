namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Associate one or more attachments to a failure
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class AssociateAttachmentsToFailure
    : AppCommandBase<AssociateAttachmentsToFailure, AssociateAttachmentsToFailure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateAttachmentsToFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateAttachmentsToFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="attachmentIds">
        /// List of primary key identifiers of the Attachments to associate to the Failure
        /// </param>
        /// <param name="failureId">
        /// Primary key identifiers of the Failure to associate to the Attachments
        /// </param>
        public Request(List<Guid> attachmentIds, Guid failureId)
        {
            ArgumentNullException.ThrowIfNull(attachmentIds);

            AttachmentIds = attachmentIds;
            FailureId = failureId;
        }

        /// <summary>
        /// List of primary key identifiers of the Attachments to associate to the Failure
        /// </summary>
        public List<Guid> AttachmentIds { get; }

        /// <summary>
        /// Primary key identifiers of the Failure to associate to the Attachments
        /// </summary>
        public Guid FailureId { get; }
    }
}
