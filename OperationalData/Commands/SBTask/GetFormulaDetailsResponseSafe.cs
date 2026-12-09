namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the GetFormulaDetailsAcknowledgeEventArgs events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetFormulaDetailsResponseSafe
    : AppCommandBase<GetFormulaDetailsResponseSafe, GetFormulaDetailsResponseSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetFormulaDetailsResponseSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetFormulaDetailsResponseSafe.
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
        /// The handle of the formula. Maximum length: 255
        /// </summary>
        public string? FormulaHandle { get; init; }

        /// <summary>
        /// The category the formula belongs to. Maximum length: 255
        /// </summary>
        public string? FormulaCategoryName { get; init; }

        /// <summary>
        /// The name of the formula. Maximum length: 255
        /// </summary>
        public string? FormulaName { get; init; }

        /// <summary>
        /// The version of the formula. Maximum length: 255
        /// </summary>
        public string? FormulaVersion { get; init; }

        /// <summary>
        /// The name of the material that is produced by the formula. Maximum length: 255
        /// </summary>
        public string? ProductName { get; init; }

        /// <summary>
        /// The code identifying the material produced by the formula. Maximum length: 255
        /// </summary>
        public string? ProductCode { get; init; }

        /// <summary>
        /// The current status of the formula. Maximum length: 255
        /// </summary>
        public string? CurrentFormulaStatus { get; init; }

        /// <summary>
        /// The current extended status of the formula. Maximum length: 255
        /// </summary>
        public string? CurrentFormulaStatusExtended { get; init; }

        /// <summary>
        /// The handle of the master recipe specialized by the formula. Maximum length: 255
        /// </summary>
        public string? MasterRecipeHandle { get; init; }

        /// <summary>
        /// The name of the master recipe. Maximum length: 255
        /// </summary>
        public string? MasterRecipeName { get; init; }

        /// <summary>
        /// The version of the master recipe. Maximum length: 255
        /// </summary>
        public string? MasterRecipeVersion { get; init; }

        /// <summary>
        /// The time stamp of the formula creation.
        /// </summary>
        public DateTimeOffset? CreationTimeStamp { get; init; }

        /// <summary>
        /// The time stamp of the last formula modification.
        /// </summary>
        public DateTimeOffset? ModificationTimeStamp { get; init; }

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
