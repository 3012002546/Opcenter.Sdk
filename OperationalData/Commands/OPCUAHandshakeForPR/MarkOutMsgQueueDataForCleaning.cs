namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Marks for cleaning the instance of the OutMsgQueue entity identified by the MessageId and SourceInstance
/// input parameter.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class MarkOutMsgQueueDataForCleaning
    : AppCommandBase<MarkOutMsgQueueDataForCleaning, MarkOutMsgQueueDataForCleaning.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MarkOutMsgQueueDataForCleaning(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MarkOutMsgQueueDataForCleaning.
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
        public Request(long messageId, string sourceInstance)
        {
            ArgumentNullException.ThrowIfNull(sourceInstance);

            MessageId = messageId;
            SourceInstance = sourceInstance;
        }

        /// <summary>
        /// Identifier of the message exchanged with the automation.
        /// </summary>
        public long MessageId { get; }

        /// <summary>
        /// The natural key identifier of automation node instance. Maximum length: 255
        /// </summary>
        public string SourceInstance { get; }
    }
}
