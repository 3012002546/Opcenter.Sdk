using Opcenter.Sdk.Librarys.SBDriver.Contracts;

namespace Opcenter.Sdk.Apps.SBTask.Commands;

/// <summary>
/// Manages the OnMoveInEventArgs events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class MoveInSafe
    : AppCommandBase<MoveInSafe, MoveInSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MoveInSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MoveInSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="moveInEventArgs">
        /// The data required by the Control System in order to fill the body of the OnMoveInEventArgs event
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
            Opcenter.Sdk.Librarys.SBDriver.Contracts.OnMoveInEventArgs moveInEventArgs,
            string xMLMessage,
            Opcenter.Sdk.Librarys.SBDriver.Contracts.MessageHeaderEventArgs messageHeader)
        {
            ArgumentNullException.ThrowIfNull(moveInEventArgs);
            ArgumentNullException.ThrowIfNull(xMLMessage);
            ArgumentNullException.ThrowIfNull(messageHeader);

            MoveInEventArgs = moveInEventArgs;
            XMLMessage = xMLMessage;
            MessageHeader = messageHeader;
        }

        /// <summary>
        /// The data required by the Control System in order to fill the body of the OnMoveInEventArgs event
        /// message.
        /// </summary>
        public OnMoveInEventArgs MoveInEventArgs { get; }

        /// <summary>
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </summary>
        public string XMLMessage { get; }

        /// <summary>
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </summary>
        public global::Opcenter.Sdk.Librarys.SBDriver.Contracts.MessageHeaderEventArgs MessageHeader { get; }
    }
}
