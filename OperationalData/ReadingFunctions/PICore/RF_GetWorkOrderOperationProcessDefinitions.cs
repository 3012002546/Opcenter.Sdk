namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Retrieves all the Process Defintions associated with the Operations of a Work Order.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderOperationProcessDefinitions
    : ReadingFunctionBase<RF_GetWorkOrderOperationProcessDefinitions, RF_GetWorkOrderOperationProcessDefinitions.Request, RF_GetWorkOrderOperationProcessDefinitions.Response>
{
    private RF_GetWorkOrderOperationProcessDefinitions()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderOperationProcessDefinitions.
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

        /// <summary>
        /// The natural identifier of the Work Order Operation to which the process definitions is associated.
        /// Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// True, to retrieve all the Process Definitions that can be manually started as Work Process.
        /// </summary>
        public bool? IsForManualExecutionOnly { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderOperationProcessDefinitions.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The unique key identifier of the Process Definition.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural identifier of the Process Definition. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The revision of the Process Definition. Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// The name of the Process Definition. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Process Definition. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The date and time of the Process Definition association.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The date and time of the last Process Definition association update.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// True, if the Process Definitions can be manually executed; False, otherwise.
        /// </summary>
        public bool? IsForManualExecution { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Operation to which the process definition is associated.
        /// Maximum length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Process. Maximum length: 255
        /// </summary>
        public string? WorkProcessNId { get; init; }

        /// <summary>
        /// Flag indicating if a Work Process has been already started from the Process Definition.
        /// </summary>
        public bool? Executed { get; init; }
    }
}
