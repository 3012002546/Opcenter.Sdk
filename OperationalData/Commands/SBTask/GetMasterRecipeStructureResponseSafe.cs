namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the GetMasterRecipeStructureAcknowledgeEventArgs events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetMasterRecipeStructureResponseSafe
    : AppCommandBase<GetMasterRecipeStructureResponseSafe, GetMasterRecipeStructureResponseSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetMasterRecipeStructureResponseSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetMasterRecipeStructureResponseSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="messageHeader">
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs messageHeader,
            string xMLMessage)
        {
            ArgumentNullException.ThrowIfNull(messageHeader);
            ArgumentNullException.ThrowIfNull(xMLMessage);

            MessageHeader = messageHeader;
            XMLMessage = xMLMessage;
        }

        /// <summary>
        /// The response Master Recipe structure Maximum length: Max
        /// </summary>
        public string? RecipeStructure { get; init; }

        /// <summary>
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs MessageHeader { get; }

        /// <summary>
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </summary>
        public string XMLMessage { get; }
    }
}
