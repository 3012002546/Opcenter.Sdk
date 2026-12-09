namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Sends an asynchronous message to Opcenter CN MOM. The Input Parameters are used as filters, to retrieve
/// the data that should compose the payload of the message. The message format is XML, respecting the B2MML
/// standard. The MessageType is ProductionPerformance.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class IOSendProductionPerformance
    : AppCommandBase<IOSendProductionPerformance, IOSendProductionPerformance.Request, IOSendProductionPerformance.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IOSendProductionPerformance(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IOSendProductionPerformance.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="adapterName">
        /// The name of the adapter. Maximum length: 255
        /// </param>
        /// <param name="messageType">
        /// The type of the message. Maximum length: 255
        /// </param>
        public Request(string adapterName, string messageType)
        {
            ArgumentNullException.ThrowIfNull(adapterName);
            ArgumentNullException.ThrowIfNull(messageType);

            AdapterName = adapterName;
            MessageType = messageType;
        }

        /// <summary>
        /// The name of the adapter. Maximum length: 255
        /// </summary>
        public string AdapterName { get; }

        /// <summary>
        /// The type of the message. Maximum length: 255
        /// </summary>
        public string MessageType { get; }

        /// <summary>
        /// The type of action that must be traced and sent to an external system. Use this property to create
        /// the payload of the message with the IteroperabilityData entities that match with the provided
        /// value for the Transaction Code. Maximum length: 255
        /// </summary>
        public string? TransactionCode { get; init; }

        /// <summary>
        /// The natural identifier of the Order. Use this property to create the payload of the message with
        /// the IteroperabilityData entities that match with the provided value for the Order. Maximum length:
        /// 255
        /// </summary>
        public string? OrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order. Use this property to create the payload of the message
        /// with the IteroperabilityData entities that match with the provided value for the Work Order.
        /// Maximum length: 255
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Operation. Use this property to create the payload of the
        /// message with the IteroperabilityData entities that match with the provided value for the Work
        /// Order Operation. Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The direction of production performance. Use this porperty to filter and provide production
        /// performance related only on the consuption or on the production. Maximum length: 255
        /// </summary>
        public string? Direction { get; init; }
    }

    /// <summary>
    /// The result returned by IOSendProductionPerformance.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The unique identifier that MIO assigns to the message. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }

        /// <summary>
        /// The unique name that MIO assigns to the message. Maximum length: 255
        /// </summary>
        public string? MessageName { get; init; }

        /// <summary>
        /// The description of the message status. Maximum length: Max
        /// </summary>
        public string? StatusDescription { get; init; }

        /// <summary>
        /// TRUE if the time out expired; FALSE otherwise.
        /// </summary>
        public bool? TimedOut { get; init; }

        /// <summary>
        /// The message timestamp returned by MIO.
        /// </summary>
        public DateTimeOffset? TimeStamp { get; init; }
    }
}
