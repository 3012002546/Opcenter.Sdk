using Opcenter.Sdk.Librarys.SBDriver.Contracts;

namespace Opcenter.Sdk.Apps.SBTask.Commands;

/// <summary>
/// Manages the OnRupStateChangedEventArgs events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class RupStateChangeSafe
    : AppCommandBase<RupStateChangeSafe, RupStateChangeSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RupStateChangeSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RupStateChangeSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="rupStateChangeEventArgs">
        /// The data required by the Control System in order to fill the body of the
        /// OnRupStateChangedEventArgs event message.
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        /// <param name="messageHeader">
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </param>
        public Request(
            Opcenter.Sdk.Librarys.SBDriver.Contracts.OnRupStateChangedEventArgs rupStateChangeEventArgs,
            string xMLMessage,
            Opcenter.Sdk.Librarys.SBDriver.Contracts.MessageHeaderEventArgs messageHeader)
        {
            ArgumentNullException.ThrowIfNull(rupStateChangeEventArgs);
            ArgumentNullException.ThrowIfNull(xMLMessage);
            ArgumentNullException.ThrowIfNull(messageHeader);

            RupStateChangeEventArgs = rupStateChangeEventArgs;
            XMLMessage = xMLMessage;
            MessageHeader = messageHeader;
        }

        /// <summary>
        /// The data required by the Control System in order to fill the body of the
        /// OnRupStateChangedEventArgs event message.
        /// </summary>
        public OnRupStateChangedEventArgs RupStateChangeEventArgs { get; }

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
