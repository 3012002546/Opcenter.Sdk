namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Disassociate one or more attachments from a failure
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class DisassociateAttachmentsFromFailure
    : AppCommandBase<DisassociateAttachmentsFromFailure, DisassociateAttachmentsFromFailure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateAttachmentsFromFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateAttachmentsFromFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nIds">
        /// List of primary key identifiers of the Attachments to disassociate to the Failure
        /// </param>
        /// <param name="failureId">
        /// Primary key identifiers of the Failure to disassociate to the Attachments
        /// </param>
        public Request(List<string> nIds, Guid failureId)
        {
            ArgumentNullException.ThrowIfNull(nIds);

            NIds = nIds;
            FailureId = failureId;
        }

        /// <summary>
        /// List of primary key identifiers of the Attachments to disassociate to the Failure
        /// </summary>
        public List<string> NIds { get; }

        /// <summary>
        /// Primary key identifiers of the Failure to disassociate to the Attachments
        /// </summary>
        public Guid FailureId { get; }
    }
}
