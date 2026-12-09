namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Creates a new Actual Equipment of a Work Order Operation. The to-be-created WoOp Actual Equipment have
/// properties that are initiated with the values of the Equipment Requirement that it is related to. The
/// commands verifies that:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationActualEquipmentToWorkOrderOperation
    : AppCommandBase<AddWorkOrderOperationActualEquipmentToWorkOrderOperation, AddWorkOrderOperationActualEquipmentToWorkOrderOperation.Request, AddWorkOrderOperationActualEquipmentToWorkOrderOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationActualEquipmentToWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationActualEquipmentToWorkOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderOperationEquipmentRequirementId">
        /// The primary key identifier of the Work Order Operation Equipment Requirement related to the
        /// to-be-created Actual Equipment.
        /// </param>
        /// <param name="actualEquipmentNId">
        /// The natural key identifier of the piece of equipment which was actually used. Maximum length: 255
        /// </param>
        public Request(Guid workOrderOperationEquipmentRequirementId, string actualEquipmentNId)
        {
            ArgumentNullException.ThrowIfNull(actualEquipmentNId);

            WorkOrderOperationEquipmentRequirementId = workOrderOperationEquipmentRequirementId;
            ActualEquipmentNId = actualEquipmentNId;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Operation Equipment Requirement related to the
        /// to-be-created Actual Equipment.
        /// </summary>
        public Guid WorkOrderOperationEquipmentRequirementId { get; }

        /// <summary>
        /// The natural key identifier of the piece of equipment which was actually used. Maximum length: 255
        /// </summary>
        public string ActualEquipmentNId { get; }
    }

    /// <summary>
    /// The result returned by AddWorkOrderOperationActualEquipmentToWorkOrderOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Actual Equipment that was created.
        /// </summary>
        public Guid? WorkOrderOperationActualEquipmentId { get; init; }
    }
}
