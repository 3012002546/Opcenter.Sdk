namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// Creates an XML file containing Sample details at configured Opcenter Connect MOM location. The command
/// performs the following checks and returns the respective error codes if the check does not pass: 12078:
/// checks if system can generate Sample Upload XML file at Opcenter Connect MOM services. The command
/// performs the following checks and returns the respective ETW error code if the check does not pass: 12006:
/// checks if Sample exists. 12009: checks if Sample is sent successfully to Opcenter Connect MOM. 12010:
/// checks if system can generate Sample XML file for Sampling Task {1}. 12011: checks if Opcenter Connect MOM
/// is configured to send Sample. 12049: checks if Message Type is specified in Opcenter Connect MOM to send
/// Sample. 12050: checks if Adapter Name is specified in Opcenter Connect MOM to send Sample.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class SendSampleDetails
    : AppCommandBase<SendSampleDetails, SendSampleDetails.Request, SendSampleDetails.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SendSampleDetails(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SendSampleDetails.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sampleNId">
        /// The identifier of the created Sample. Maximum length: 255
        /// </param>
        /// <param name="adapterName">
        /// The name of the File Adapter configured on Opcenter Connect MOM Web Application. Maximum length:
        /// 255
        /// </param>
        /// <param name="messageType">
        /// The name of Message Type configured using Opcenter Connect MOM Web Application. Maximum length:
        /// 255
        /// </param>
        public Request(string sampleNId, string adapterName, string messageType)
        {
            ArgumentNullException.ThrowIfNull(sampleNId);
            ArgumentNullException.ThrowIfNull(adapterName);
            ArgumentNullException.ThrowIfNull(messageType);

            SampleNId = sampleNId;
            AdapterName = adapterName;
            MessageType = messageType;
        }

        /// <summary>
        /// The identifier of the created Sample. Maximum length: 255
        /// </summary>
        public string SampleNId { get; }

        /// <summary>
        /// The name of the File Adapter configured on Opcenter Connect MOM Web Application. Maximum length:
        /// 255
        /// </summary>
        public string AdapterName { get; }

        /// <summary>
        /// The name of Message Type configured using Opcenter Connect MOM Web Application. Maximum length:
        /// 255
        /// </summary>
        public string MessageType { get; }

        /// <summary>
        /// The natural identifier of the associated Sampling Task. Maximum length: 255
        /// </summary>
        public string? TaskNId { get; init; }
    }

    /// <summary>
    /// The result returned by SendSampleDetails.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The unique identifier that Opcenter Connect MOM assigns to the message. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }

        /// <summary>
        /// The unique name that Opcenter Connect MOM assigns to the message. Maximum length: 255
        /// </summary>
        public string? MessageName { get; init; }

        /// <summary>
        /// The description of the message status returned by Opcenter Connect MOM. Maximum length: 255
        /// </summary>
        public string? StatusDescription { get; init; }

        /// <summary>
        /// TRUE if the time out expired; FALSE otherwise.
        /// </summary>
        public bool? TimedOut { get; init; }

        /// <summary>
        /// The message timestamp returned by Opcenter Connect MOM.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }
    }
}
