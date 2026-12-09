namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Change the status instance of the OutMsgQueue entity identified by the MessageId and SourceInstance input
/// parameter.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class ChangeStatusOutMsgQueueData
    : AppCommandBase<ChangeStatusOutMsgQueueData, ChangeStatusOutMsgQueueData.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ChangeStatusOutMsgQueueData(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ChangeStatusOutMsgQueueData.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="messageId">
        /// Identifier of the message exchanged with the automation.
        /// </param>
        /// <param name="sourceInstance">
        /// The natural key identifier of automation node instance. Maximum length: 255
        /// </param>
        /// <param name="status">
        /// Status of the message to be changed Maximum length: 255
        /// </param>
        public Request(long messageId, string sourceInstance, string status)
        {
            ArgumentNullException.ThrowIfNull(sourceInstance);
            ArgumentNullException.ThrowIfNull(status);

            MessageId = messageId;
            SourceInstance = sourceInstance;
            Status = status;
        }

        /// <summary>
        /// Identifier of the message exchanged with the automation.
        /// </summary>
        public long MessageId { get; }

        /// <summary>
        /// The natural key identifier of automation node instance. Maximum length: 255
        /// </summary>
        public string SourceInstance { get; }

        /// <summary>
        /// Status of the message to be changed Maximum length: 255
        /// </summary>
        public string Status { get; }
    }
}
