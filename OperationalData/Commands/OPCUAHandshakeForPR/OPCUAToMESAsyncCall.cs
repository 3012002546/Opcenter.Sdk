namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Reads the properties of the selected Automation Node and creates an instance of the MsgQueueData entity,
/// calling the CreateMsgQueueData command. If the creation of the entity is successful, the property of the
/// Automation Node named "acknowledgeNo" is set equal to the value of the sequenceNo command input parameter.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class OPCUAToMESAsyncCall
    : AppCommandBase<OPCUAToMESAsyncCall, OPCUAToMESAsyncCall.Request, OPCUAToMESAsyncCall.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public OPCUAToMESAsyncCall(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for OPCUAToMESAsyncCall.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sequenceNo">
        /// The Opcenter SequenceNo input field.
        /// </param>
        /// <param name="automationNodeInstance">
        /// The Opcenter AutomationNodeInstance input field. Maximum length: 255.
        /// </param>
        /// <param name="messageType">
        /// The Opcenter MessageType input field. Maximum length: 255.
        /// </param>
        public Request(long sequenceNo, string automationNodeInstance, string messageType)
        {
            ArgumentNullException.ThrowIfNull(automationNodeInstance);
            ArgumentNullException.ThrowIfNull(messageType);

            SequenceNo = sequenceNo;
            AutomationNodeInstance = automationNodeInstance;
            MessageType = messageType;
        }

        /// <summary>
        /// The Opcenter SequenceNo input field.
        /// </summary>
        public long SequenceNo { get; }

        /// <summary>
        /// The Opcenter AutomationNodeInstance input field. Maximum length: 255.
        /// </summary>
        public string AutomationNodeInstance { get; }

        /// <summary>
        /// The Opcenter MessageType input field. Maximum length: 255.
        /// </summary>
        public string MessageType { get; }
    }

    /// <summary>
    /// The result returned by OPCUAToMESAsyncCall.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter ReturnValue output field.
        /// </summary>
        public long? ReturnValue { get; init; }
    }
}
