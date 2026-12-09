using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the OnBatchStateChanged events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class BatchStateChangedSafe
    : AppCommandBase<BatchStateChangedSafe, BatchStateChangedSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public BatchStateChangedSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for BatchStateChangedSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="batchDetails">
        /// The data of the batch whose status has been changed in the control system.
        /// </param>
        /// <param name="parameters">
        /// The parameters of the batch whose status has been changed.
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        /// <param name="messageHeader">
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </param>
        /// <param name="executeInternalBusinnesLogic">
        /// -
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.BatchDetailProperties batchDetails,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.ParameterGet> parameters,
            string xMLMessage,
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs messageHeader,
            bool executeInternalBusinnesLogic)
        {
            ArgumentNullException.ThrowIfNull(batchDetails);
            ArgumentNullException.ThrowIfNull(parameters);
            ArgumentNullException.ThrowIfNull(xMLMessage);
            ArgumentNullException.ThrowIfNull(messageHeader);

            BatchDetails = batchDetails;
            Parameters = parameters;
            XMLMessage = xMLMessage;
            MessageHeader = messageHeader;
            ExecuteInternalBusinnesLogic = executeInternalBusinnesLogic;
        }

        /// <summary>
        /// The data of the batch whose status has been changed in the control system.
        /// </summary>
        public BatchDetailProperties BatchDetails { get; }

        /// <summary>
        /// The time in which the Notification has been created
        /// </summary>
        public DateTimeOffset? NotificationTime { get; init; }

        /// <summary>
        /// The parameters of the batch whose status has been changed.
        /// </summary>
        public List<ParameterGet> Parameters { get; }

        /// <summary>
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </summary>
        public string XMLMessage { get; }

        /// <summary>
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs MessageHeader { get; }

        /// <summary>
        /// -
        /// </summary>
        public bool ExecuteInternalBusinnesLogic { get; }
    }
}
