namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Fetches the details of the Inspection Order associated with the Work Order.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderInspectionOrder
    : ReadingFunctionBase<RF_GetWorkOrderInspectionOrder, RF_GetWorkOrderInspectionOrder.Request, RF_GetWorkOrderInspectionOrder.Response>
{
    private RF_GetWorkOrderInspectionOrder()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderInspectionOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderId">
        /// The natural identifier of Work Order.
        /// </param>
        public Request(Guid workOrderId)
        {
            WorkOrderId = workOrderId;
        }

        /// <summary>
        /// The natural identifier of Work Order.
        /// </summary>
        public Guid WorkOrderId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderInspectionOrder.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The guid of Inspection Order.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural identifier of Inspection Order. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of Inspection Order. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information about Inspection Order. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The creation date of Inspection Order.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The last updated date of Inspection Order.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// The status of Inspection Order. Maximum length: 255
        /// </summary>
        public string? Status { get; init; }
    }
}
