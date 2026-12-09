using Opcenter.Sdk.OperationalData.Entitys.Types.IN_MSG_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Create an instance of the MsgQueue entity and relative MsgQueueDictionary entity.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class CreateMsgQueueData
    : AppCommandBase<CreateMsgQueueData, CreateMsgQueueData.Request, CreateMsgQueueData.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMsgQueueData(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMsgQueueData.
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
        /// <param name="messageType">
        /// Type of message arrived from the automation. Maximum length: 255
        /// </param>
        /// <param name="sourceInstance">
        /// The natural key identifier of automation node instance. Maximum length: 255
        /// </param>
        /// <param name="externalSystem">
        /// Type of system in communication. Maximum length: 255
        /// </param>
        /// <param name="dictionaries">
        /// A list of message parameters.
        /// </param>
        public Request(
            long messageId,
            DateTimeOffset timeStamp,
            string messageType,
            string sourceInstance,
            string externalSystem,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.IN_MSG_OP.Contracts.DictionaryParameterTypeCreate> dictionaries)
        {
            ArgumentNullException.ThrowIfNull(messageType);
            ArgumentNullException.ThrowIfNull(sourceInstance);
            ArgumentNullException.ThrowIfNull(externalSystem);
            ArgumentNullException.ThrowIfNull(dictionaries);

            MessageId = messageId;
            TimeStamp = timeStamp;
            MessageType = messageType;
            SourceInstance = sourceInstance;
            ExternalSystem = externalSystem;
            Dictionaries = dictionaries;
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
        /// Type of message arrived from the automation. Maximum length: 255
        /// </summary>
        public string MessageType { get; }

        /// <summary>
        /// The natural key identifier of automation node instance. Maximum length: 255
        /// </summary>
        public string SourceInstance { get; }

        /// <summary>
        /// Type of system in communication. Maximum length: 255
        /// </summary>
        public string ExternalSystem { get; }

        /// <summary>
        /// A list of message parameters.
        /// </summary>
        public List<DictionaryParameterTypeCreate> Dictionaries { get; }
    }

    /// <summary>
    /// The result returned by CreateMsgQueueData.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the message queue that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
