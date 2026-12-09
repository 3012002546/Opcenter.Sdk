using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Associates to the specified Work Order Operation the given list of Equipment Requirements. Reminder: an
/// Equipment Requirement could be a piece of Equipment, or an Equipment Group, or both. Checks if the Work
/// Order Operation exists. Throws the error 10948 otherwise. Checks if the Work Order Operation is Frozen.
/// Throws the error 10992 otherwise. Then for each Equipment Requirement of the given list, the command
/// performs the following checks:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperation
    : AppCommandBase<AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperation, AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperation.Request, AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderOperationId">
        /// The primary key identifier of the Work Order Operation to be updated.
        /// </param>
        public Request(Guid workOrderOperationId)
        {
            WorkOrderOperationId = workOrderOperationId;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Operation to be updated.
        /// </summary>
        public Guid WorkOrderOperationId { get; }

        /// <summary>
        /// The list of Work Order Operation Equipment Requirements to be aassociated.
        /// </summary>
        public List<ReferenceWorkOrderOperationEquipmentRequirementParameterType>? WorkOrderOperationEquipmentRequirements { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsCommandCalledFromCreateWorkOrder { get; init; }
    }

    /// <summary>
    /// The result returned by AddWorkOrderOperationEquipmentRequirementsToWorkOrderOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Work Order Operation Equipment Requirement that have
        /// been associated to the Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationEquipmentRequirementIds { get; init; }
    }
}
