namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Retrieves all the Work Processes started from all the Work Order Operations of a specific Work Order.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderOperationWorkProcess
    : ReadingFunctionBase<RF_GetWorkOrderOperationWorkProcess, RF_GetWorkOrderOperationWorkProcess.Request, RF_GetWorkOrderOperationWorkProcess.Response>
{
    private RF_GetWorkOrderOperationWorkProcess()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderOperationWorkProcess.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </param>
        public Request(string workOrderNId)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);

            WorkOrderNId = workOrderNId;
        }

        /// <summary>
        /// The natural identifier of the Work Order. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderOperationWorkProcess.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The unique key identifier of the Work Process.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural identifier of the Work Process. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of the Work Process. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Process. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural identifier of the status of the Work Process. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// The creation date time of the Work Process.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The date and time of the last Work Process update.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// Wrok Order Id to which the Work Process has been linked to.
        /// </summary>
        public Guid? WorkOrderId { get; init; }

        /// <summary>
        /// The unique key identifier of the Wrok Order Operation the Work Process is associated with.
        /// </summary>
        public Guid? WorkOrderOperationId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Operation the Work Process is associated with. Maximum
        /// length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The natural identifier of the Process Definition. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionNId { get; init; }

        /// <summary>
        /// The revision of the Process Definition. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// The name of the Process Definition. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionName { get; init; }

        /// <summary>
        /// The name of the Work Order Operation the Work Process is associated with. Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationName { get; init; }
    }
}
