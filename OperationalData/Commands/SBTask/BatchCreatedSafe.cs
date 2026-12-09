using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the OnBatchCreated events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class BatchCreatedSafe
    : AppCommandBase<BatchCreatedSafe, BatchCreatedSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public BatchCreatedSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for BatchCreatedSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="batchDetails">
        /// Batch data retrieved from the batch system.
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        /// <param name="messageHeader">
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.BatchDetailProperties batchDetails,
            string xMLMessage,
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs messageHeader)
        {
            ArgumentNullException.ThrowIfNull(batchDetails);
            ArgumentNullException.ThrowIfNull(xMLMessage);
            ArgumentNullException.ThrowIfNull(messageHeader);

            BatchDetails = batchDetails;
            XMLMessage = xMLMessage;
            MessageHeader = messageHeader;
        }

        /// <summary>
        /// Batch data retrieved from the batch system.
        /// </summary>
        public BatchDetailProperties BatchDetails { get; }

        /// <summary>
        /// The time in which the Notification has been created
        /// </summary>
        public DateTimeOffset? NotificationTime { get; init; }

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
