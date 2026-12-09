namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Create an extension of the OutMsgQueue entity by adding information on WorkOrderNId and
/// WorkOrderOperationNId.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class CreateOutMsgQueueExtendedData
    : AppCommandBase<CreateOutMsgQueueExtendedData, CreateOutMsgQueueExtendedData.Request, CreateOutMsgQueueExtendedData.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateOutMsgQueueExtendedData(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateOutMsgQueueExtendedData.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="outMsgQueueId">
        /// The OutMsgQueue entity identifier.
        /// </param>
        public Request(Guid outMsgQueueId)
        {
            OutMsgQueueId = outMsgQueueId;
        }

        /// <summary>
        /// The OutMsgQueue entity identifier.
        /// </summary>
        public Guid OutMsgQueueId { get; }

        /// <summary>
        /// The Work Order natural key identifier. Maximum length: 255
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// The Work Order Operation natural key identifier. Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateOutMsgQueueExtendedData.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The OutMsgQueueExtended identifier.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
