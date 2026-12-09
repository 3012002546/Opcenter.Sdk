namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// It propagates the status of the Work Order to the Work Order Operations that have a compatible behavior.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class WorkOrderStatusPropagation
    : AppCommandBase<WorkOrderStatusPropagation, WorkOrderStatusPropagation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public WorkOrderStatusPropagation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for WorkOrderStatusPropagation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// The natural key identifier of the Work Order to download. Maximum length: 255
        /// </param>
        /// <param name="status">
        /// The Status Verb used for the change status action. Maximum length: 255
        /// </param>
        public Request(string workOrderNId, string status)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);
            ArgumentNullException.ThrowIfNull(status);

            WorkOrderNId = workOrderNId;
            Status = status;
        }

        /// <summary>
        /// The natural key identifier of the Work Order to download. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The Status Verb used for the change status action. Maximum length: 255
        /// </summary>
        public string Status { get; }
    }
}
