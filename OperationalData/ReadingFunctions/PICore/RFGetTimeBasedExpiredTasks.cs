namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Fetches the Tasks that got expired due to expiration of Timer in Time based quality execution.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RFGetTimeBasedExpiredTasks
    : ReadingFunctionBase<RFGetTimeBasedExpiredTasks, RFGetTimeBasedExpiredTasks.Request, RFGetTimeBasedExpiredTasks.Response>
{
    private RFGetTimeBasedExpiredTasks()
    {
    }

    /// <summary>
    /// Input parameters for RFGetTimeBasedExpiredTasks.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderNId">
        /// The natural identifier of related WorkOrder. Maximum length: 255
        /// </param>
        public Request(string workOrderNId)
        {
            ArgumentNullException.ThrowIfNull(workOrderNId);

            WorkOrderNId = workOrderNId;
        }

        /// <summary>
        /// The natural identifier of related WorkOrder. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }

        /// <summary>
        /// The natural identifier of related WorkOrderOperation. Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }
    }

    /// <summary>
    /// One record returned by RFGetTimeBasedExpiredTasks.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The guid of related Task.
        /// </summary>
        public Guid? TaskId { get; init; }

        /// <summary>
        /// An indicator to identify if the Task is expired.
        /// </summary>
        public bool? IsTaskExpired { get; init; }
    }
}
