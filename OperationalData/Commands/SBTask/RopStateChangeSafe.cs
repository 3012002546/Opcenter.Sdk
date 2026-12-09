using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the OnRopStateChangedEventArgs events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class RopStateChangeSafe
    : AppCommandBase<RopStateChangeSafe, RopStateChangeSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RopStateChangeSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RopStateChangeSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ropStateChangeEventArgs">
        /// The data required by the Control System in order to fill the body of the
        /// OnRopStateChangedEventArgs event message.
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        /// <param name="messageHeader">
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.OnRopStateChangedEventArgs ropStateChangeEventArgs,
            string xMLMessage,
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs messageHeader)
        {
            ArgumentNullException.ThrowIfNull(ropStateChangeEventArgs);
            ArgumentNullException.ThrowIfNull(xMLMessage);
            ArgumentNullException.ThrowIfNull(messageHeader);

            RopStateChangeEventArgs = ropStateChangeEventArgs;
            XMLMessage = xMLMessage;
            MessageHeader = messageHeader;
        }

        /// <summary>
        /// The data required by the Control System in order to fill the body of the
        /// OnRopStateChangedEventArgs event message.
        /// </summary>
        public OnRopStateChangedEventArgs RopStateChangeEventArgs { get; }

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
