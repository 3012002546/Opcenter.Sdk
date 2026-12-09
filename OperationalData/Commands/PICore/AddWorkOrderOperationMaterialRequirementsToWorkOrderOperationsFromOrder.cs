namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Associates, to the specified Order Work Orders, the list of Material Requirements that will be used during
/// the execution.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationMaterialRequirementsToWorkOrderOperationsFromOrder
    : AppCommandBase<AddWorkOrderOperationMaterialRequirementsToWorkOrderOperationsFromOrder, AddWorkOrderOperationMaterialRequirementsToWorkOrderOperationsFromOrder.Request, AddWorkOrderOperationMaterialRequirementsToWorkOrderOperationsFromOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationMaterialRequirementsToWorkOrderOperationsFromOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationMaterialRequirementsToWorkOrderOperationsFromOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="orderNId">
        /// The natural key identifier of the Order. Maximum length: 255
        /// </param>
        /// <param name="workOrderNId">
        /// The natural key identifier of the WorkOrder. Maximum length: Max
        /// </param>
        public Request(string orderNId, string workOrderNId)
        {
            ArgumentNullException.ThrowIfNull(orderNId);
            ArgumentNullException.ThrowIfNull(workOrderNId);

            OrderNId = orderNId;
            WorkOrderNId = workOrderNId;
        }

        /// <summary>
        /// The natural key identifier of the Order. Maximum length: 255
        /// </summary>
        public string OrderNId { get; }

        /// <summary>
        /// The natural key identifier of the WorkOrder. Maximum length: Max
        /// </summary>
        public string WorkOrderNId { get; }
    }

    /// <summary>
    /// The result returned by AddWorkOrderOperationMaterialRequirementsToWorkOrderOperationsFromOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Material Requirements that have been associated to the
        /// Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationMaterialRequirementIds { get; init; }
    }
}
