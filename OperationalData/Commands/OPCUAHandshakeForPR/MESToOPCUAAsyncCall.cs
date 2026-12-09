using Opcenter.Sdk.OperationalData.Entitys.Types.IN_MSG_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// MESToOPCUAAsyncCall Download the entire Work Order or single Work Order Operation and creates an instance
/// of the OutMsgQueueData entity, calling the CreateOutMsgQueueData command. If the download of the entire
/// Work Order or single Work Order Operation is successful, the property of the Automation Node named
/// "sequenceNo" is set with a value increased by 1 compared to automation.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class MESToOPCUAAsyncCall
    : AppCommandBase<MESToOPCUAAsyncCall, MESToOPCUAAsyncCall.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MESToOPCUAAsyncCall(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MESToOPCUAAsyncCall.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationNodeInstance">
        /// The Opcenter AutomationNodeInstance input field. Maximum length: 255.
        /// </param>
        /// <param name="messageType">
        /// The Opcenter MessageType input field. Maximum length: 255.
        /// </param>
        public Request(string automationNodeInstance, string messageType)
        {
            ArgumentNullException.ThrowIfNull(automationNodeInstance);
            ArgumentNullException.ThrowIfNull(messageType);

            AutomationNodeInstance = automationNodeInstance;
            MessageType = messageType;
        }

        /// <summary>
        /// The Opcenter AutomationNodeInstance input field. Maximum length: 255.
        /// </summary>
        public string AutomationNodeInstance { get; }

        /// <summary>
        /// The Opcenter MessageType input field. Maximum length: 255.
        /// </summary>
        public string MessageType { get; }

        /// <summary>
        /// The Opcenter Parameters input field.
        /// </summary>
        public List<DictionaryParameterTypeCreate>? Parameters { get; init; }
    }
}
