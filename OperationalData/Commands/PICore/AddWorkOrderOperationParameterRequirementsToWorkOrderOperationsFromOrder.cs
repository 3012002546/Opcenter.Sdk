namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Associates the Parameter Requirements to Work Order Operations of a Work Order respectively to the
/// Parameter Requirements of Order Operations of a given Order. Verifies that the Order exists, that the Work
/// Order exists and is not frozen, that the Work Order Parameter Requirements do not already exist for the
/// related Work Order Operation, or errors will be raised.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationParameterRequirementsToWorkOrderOperationsFromOrder
    : AppCommandBase<AddWorkOrderOperationParameterRequirementsToWorkOrderOperationsFromOrder, AddWorkOrderOperationParameterRequirementsToWorkOrderOperationsFromOrder.Request, AddWorkOrderOperationParameterRequirementsToWorkOrderOperationsFromOrder.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationParameterRequirementsToWorkOrderOperationsFromOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationParameterRequirementsToWorkOrderOperationsFromOrder.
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
        /// The natural key identifier of the WorkOrder. Maximum length: 255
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
        /// The natural key identifier of the WorkOrder. Maximum length: 255
        /// </summary>
        public string WorkOrderNId { get; }
    }

    /// <summary>
    /// The result returned by AddWorkOrderOperationParameterRequirementsToWorkOrderOperationsFromOrder.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Parameter Requirements that have been associated to the
        /// Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationParameterRequirementIds { get; init; }
    }
}
