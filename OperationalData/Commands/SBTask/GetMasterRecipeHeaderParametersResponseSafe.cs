using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the GetMasterRecipeHeaderParametersAcknowledgeEventArgs events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetMasterRecipeHeaderParametersResponseSafe
    : AppCommandBase<GetMasterRecipeHeaderParametersResponseSafe, GetMasterRecipeHeaderParametersResponseSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetMasterRecipeHeaderParametersResponseSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetMasterRecipeHeaderParametersResponseSafe.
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
        /// The handle of the master recipe. Maximum length: 255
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
        /// The list of master recipe header parameters.
        /// </summary>
        public List<ParameterGet>? Parameters { get; init; }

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
