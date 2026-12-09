namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Manages the Change Status notification from Shop Floor for Work Orders or Work Order Operations. If the
/// WorkOrderOperationNId parameter is set as input of the command, the SetWorkOrderOperationStatus command is
/// called. If the command call is not successful, error -10948 is returned. Otherwise, the SetWorkOrderStatus
/// command is called. If the command call is not successful, error -10937 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class ChangeStatusNotification
    : AppCommandBase<ChangeStatusNotification, ChangeStatusNotification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ChangeStatusNotification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ChangeStatusNotification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </param>
        /// <param name="status">
        /// The Status Verb used for the change status action. This verb must be the same used inside the
        /// status machine for the required status transition. Maximum length: 255
        /// </param>
        public Request(string workOrderNId, string status)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);
            ArgumentNullException.ThrowIfNull(status);

            WorkOrderNId = workOrderNId;
            Status = status;
        }

        /// <summary>
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The natural identifier of the Work Order Operation. Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The Status Verb used for the change status action. This verb must be the same used inside the
        /// status machine for the required status transition. Maximum length: 255
        /// </summary>
        public string Status { get; }

        /// <summary>
        /// The timestamp of the action executed in Shop Floor.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }
    }
}
