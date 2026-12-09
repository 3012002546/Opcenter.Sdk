namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Removes the association between the Work Order Operation and the actual Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UnsetWorkOrderOperationActualEquipment
    : AppCommandBase<UnsetWorkOrderOperationActualEquipment, UnsetWorkOrderOperationActualEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetWorkOrderOperationActualEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetWorkOrderOperationActualEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderOperationId">
        /// The primary identifier of the Work Order Operation.
        /// </param>
        public Request(Guid workOrderOperationId)
        {
            WorkOrderOperationId = workOrderOperationId;
        }

        /// <summary>
        /// The primary identifier of the Work Order Operation.
        /// </summary>
        public Guid WorkOrderOperationId { get; }
    }
}
