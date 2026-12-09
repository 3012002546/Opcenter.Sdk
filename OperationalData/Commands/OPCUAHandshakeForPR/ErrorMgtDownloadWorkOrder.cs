namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Deletes the OutMsgQueue entity specified by the MessageId and SourceInstance input parameters value, and
/// changes the Work Order or Work Order Operation status according to the value of the Verb input parameter.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class ErrorMgtDownloadWorkOrder
    : AppCommandBase<ErrorMgtDownloadWorkOrder, ErrorMgtDownloadWorkOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ErrorMgtDownloadWorkOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ErrorMgtDownloadWorkOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The identifier of the OutMsgQueue entity.
        /// </summary>
        public long? MessageId { get; init; }

        /// <summary>
        /// The Automation Node Instance natural key identifier. Maximum length: 255
        /// </summary>
        public string? SourceInstance { get; init; }

        /// <summary>
        /// The Work Order natural key identifier. Maximum length: 255
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// The Work Order Operation natural key identifier. Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Verb which identifies the transition to be called upon the Work
        /// Order or Work Order Operation. Maximum length: 255
        /// </summary>
        public string? Verb { get; init; }
    }
}
