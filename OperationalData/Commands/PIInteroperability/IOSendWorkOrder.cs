namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Asynchroneously sends a message to MIO, containing a few details of a Work Order, meaning its main
/// properties and its operations. But the command allows to send only one Work Order Operation (and not all
/// of them) if you specify the parameter WorkOrderOperationNId. Note: For each Work Order Operation, are
/// sent: the Equipment and Material requirements and the Actual Equipment list. To verify that the command
/// successfully has executed, consult the value of the output parameter StatusDescription.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class IOSendWorkOrder
    : AppCommandBase<IOSendWorkOrder, IOSendWorkOrder.Request, IOSendWorkOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IOSendWorkOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IOSendWorkOrder.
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
        /// <param name="workOrderNId">
        /// The natural identifier of the Work Order. Use this property to create the payload of the message
        /// with the IteroperabilityData entities that match with the provided value for the Work Order.
        /// Maximum length: 255
        /// </param>
        public Request(string adapterName, string messageType, string workOrderNId)
        {
            ArgumentNullException.ThrowIfNull(adapterName);
            ArgumentNullException.ThrowIfNull(messageType);
            ArgumentNullException.ThrowIfNull(workOrderNId);

            AdapterName = adapterName;
            MessageType = messageType;
            WorkOrderNId = workOrderNId;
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
        /// If this parameter contains a value, the payload of the message will only contain the Work Order
        /// Operation identified by the value of WorkOrderOperationNId (along with the main properties of the
        /// respective Work Order). Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order. Use this property to create the payload of the message
        /// with the IteroperabilityData entities that match with the provided value for the Work Order.
        /// Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }
    }

    /// <summary>
    /// The result returned by IOSendWorkOrder.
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
        /// The description of the message status returned by MIO. Maximum length: 255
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
