namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Disassociate one or more failures from specified attachment
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class DisassociateFailuresFromAttachment
    : AppCommandBase<DisassociateFailuresFromAttachment, DisassociateFailuresFromAttachment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateFailuresFromAttachment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateFailuresFromAttachment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="failureIds">
        /// List of primary key identifiers of the failures to disassociate from attachment.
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
        /// List of primary key identifiers of the failures to disassociate from attachment.
        /// </summary>
        public List<Guid> FailureIds { get; }

        /// <summary>
        /// The primary key identifier of the Attachment
        /// </summary>
        public Guid AttachmentId { get; }
    }
}
