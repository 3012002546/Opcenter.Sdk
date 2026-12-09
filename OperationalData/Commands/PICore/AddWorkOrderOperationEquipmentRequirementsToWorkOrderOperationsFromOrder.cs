namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Associates the Equipment Requirements to Work Order Operations of a Work Order respectively to the
/// Equipment Requirements of Order Operations of a given Order. For each Work Order Operation, gets the
/// matching Order Operation and updates the Work Order Operation if there are Equipment Requirements.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperationsFromOrder
    : AppCommandBase<AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperationsFromOrder, AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperationsFromOrder.Request, AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperationsFromOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperationsFromOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperationsFromOrder.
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
    /// The result returned by AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperationsFromOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Equipment Requirements that have been associated to the
        /// Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationEquipmentRequirementIds { get; init; }
    }
}
