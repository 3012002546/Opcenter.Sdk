namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Sets the Work Order Operation that must be executed on the actual Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class SetWorkOrderOperationActualEquipment
    : AppCommandBase<SetWorkOrderOperationActualEquipment, SetWorkOrderOperationActualEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkOrderOperationActualEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkOrderOperationActualEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderOperationId">
        /// The primary identifier of the Work Order Operation.
        /// </param>
        /// <param name="actualEquipmentNId">
        /// The natural identifier of the Equipment set to Actual. Maximum length: 255
        /// </param>
        public Request(Guid workOrderOperationId, string actualEquipmentNId)
        {
            ArgumentNullException.ThrowIfNull(actualEquipmentNId);

            WorkOrderOperationId = workOrderOperationId;
            ActualEquipmentNId = actualEquipmentNId;
        }

        /// <summary>
        /// The primary identifier of the Work Order Operation.
        /// </summary>
        public Guid WorkOrderOperationId { get; }

        /// <summary>
        /// The natural identifier of the Equipment set to Actual. Maximum length: 255
        /// </summary>
        public string ActualEquipmentNId { get; }
    }
}
