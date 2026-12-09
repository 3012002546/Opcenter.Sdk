using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the OnBatchSaved events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class BatchSavedSafe
    : AppCommandBase<BatchSavedSafe, BatchSavedSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public BatchSavedSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for BatchSavedSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="batchSavedEventArgs">
        /// The data required by the Control System in order to fill the body of the OnBatchSaved event
        /// message.
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        /// <param name="messageHeader">
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.OnBatchSavedEventArgs batchSavedEventArgs,
            string xMLMessage,
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs messageHeader)
        {
            ArgumentNullException.ThrowIfNull(batchSavedEventArgs);
            ArgumentNullException.ThrowIfNull(xMLMessage);
            ArgumentNullException.ThrowIfNull(messageHeader);

            BatchSavedEventArgs = batchSavedEventArgs;
            XMLMessage = xMLMessage;
            MessageHeader = messageHeader;
        }

        /// <summary>
        /// The data required by the Control System in order to fill the body of the OnBatchSaved event
        /// message.
        /// </summary>
        public OnBatchSavedEventArgs BatchSavedEventArgs { get; }

        /// <summary>
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </summary>
        public string XMLMessage { get; }

        /// <summary>
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs MessageHeader { get; }
    }
}
