using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the GetAllFormulaForMasterRecipeAcknowledgeEventArgs events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetAllFormulaForMasterRecipeResponseSafe
    : AppCommandBase<GetAllFormulaForMasterRecipeResponseSafe, GetAllFormulaForMasterRecipeResponseSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetAllFormulaForMasterRecipeResponseSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetAllFormulaForMasterRecipeResponseSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="formulaList">
        /// The response Formula list
        /// </param>
        /// <param name="messageHeader">
        /// The Message Header content (MessageAction, MessageDestination, MessageId, MessagePCellName,
        /// MessageRequestId, MessageSource, MessageTimestamp, MessageType)
        /// </param>
        /// <param name="xMLMessage">
        /// The XMLMessage content the full notification message in XML format Maximum length: Max
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.FormulaGet> formulaList,
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs messageHeader,
            string xMLMessage)
        {
            ArgumentNullException.ThrowIfNull(formulaList);
            ArgumentNullException.ThrowIfNull(messageHeader);
            ArgumentNullException.ThrowIfNull(xMLMessage);

            FormulaList = formulaList;
            MessageHeader = messageHeader;
            XMLMessage = xMLMessage;
        }

        /// <summary>
        /// The response Formula list
        /// </summary>
        public List<FormulaGet> FormulaList { get; }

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
