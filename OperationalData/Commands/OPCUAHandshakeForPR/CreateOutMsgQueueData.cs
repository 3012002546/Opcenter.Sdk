namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Create an instance of the OutMsgQueue entity.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class CreateOutMsgQueueData
    : AppCommandBase<CreateOutMsgQueueData, CreateOutMsgQueueData.Request, CreateOutMsgQueueData.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateOutMsgQueueData(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateOutMsgQueueData.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="messageId">
        /// Identifier of the message exchanged with the automation.
        /// </param>
        /// <param name="timeStamp">
        /// Timestamp of the message.
        /// </param>
        /// <param name="sourceInstance">
        /// The natural key identifier of automation node instance. Maximum length: 255
        /// </param>
        /// <param name="messageType">
        /// Type of message arrived from the mes. Maximum length: 255
        /// </param>
        public Request(long messageId, DateTimeOffset timeStamp, string sourceInstance, string messageType)
        {
            ArgumentNullException.ThrowIfNull(sourceInstance);
            ArgumentNullException.ThrowIfNull(messageType);

            MessageId = messageId;
            TimeStamp = timeStamp;
            SourceInstance = sourceInstance;
            MessageType = messageType;
        }

        /// <summary>
        /// Identifier of the message exchanged with the automation.
        /// </summary>
        public long MessageId { get; }

        /// <summary>
        /// Timestamp of the message.
        /// </summary>
        public DateTimeOffset TimeStamp { get; }

        /// <summary>
        /// The natural key identifier of automation node instance. Maximum length: 255
        /// </summary>
        public string SourceInstance { get; }

        /// <summary>
        /// Message Status. Maximum length: 255
        /// </summary>
        public string? Status { get; init; }

        /// <summary>
        /// Type of message arrived from the mes. Maximum length: 255
        /// </summary>
        public string MessageType { get; }
    }

    /// <summary>
    /// The result returned by CreateOutMsgQueueData.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the message queue that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
