using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the OnActValReadEventArgs events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ActValReadSafe
    : AppCommandBase<ActValReadSafe, ActValReadSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ActValReadSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ActValReadSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="actValReadEventArgs">
        /// The data required by the Control System in order to fill the body of the OnActValReadEventArgs
        /// event message.
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        /// <param name="messageHeader">
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.OnActValReadEventArgs actValReadEventArgs,
            string xMLMessage,
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs messageHeader)
        {
            ArgumentNullException.ThrowIfNull(actValReadEventArgs);
            ArgumentNullException.ThrowIfNull(xMLMessage);
            ArgumentNullException.ThrowIfNull(messageHeader);

            ActValReadEventArgs = actValReadEventArgs;
            XMLMessage = xMLMessage;
            MessageHeader = messageHeader;
        }

        /// <summary>
        /// The data required by the Control System in order to fill the body of the OnActValReadEventArgs
        /// event message.
        /// </summary>
        public OnActValReadEventArgs ActValReadEventArgs { get; }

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
