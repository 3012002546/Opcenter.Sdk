using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Resets and/or Updates one or more properties of a Work Order Operation and its extension.�The command
/// resets a property when it has been set to empty and updates its value, if specified. The command may
/// return the following error codes, during its execution:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkOrderOperationExtended
    : AppCommandBase<UpdateWorkOrderOperationExtended, UpdateWorkOrderOperationExtended.Request, UpdateWorkOrderOperationExtended.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderOperationExtended(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderOperationExtended.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Work Order Operation to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the Work Order Operation to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural identifier of the Operation. Maximum length: 255
        /// </summary>
        public string? OperationNId { get; init; }

        /// <summary>
        /// The revision of the Operation. If empty, the current revision of the Operation is used. Maximum
        /// length: 128.
        /// </summary>
        public string? OperationRevision { get; init; }

        /// <summary>
        /// The name of the Work Order Operation. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Order Operation. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The sequence number of the Work Order Operation inside the Work Order.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment where the Work Order Operation is executed. Maximum
        /// length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Operation Status. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// The natural identifier of the State Machine to which the Status of the Work Order Operation
        /// belongs. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment to be set as actual. Maximum length: 255
        /// </summary>
        public string? ActualEquipmentNId { get; init; }

        /// <summary>
        /// The actual start time of the Work Order Operation.
        /// </summary>
        public DateTimeOffset? ActualStartTime { get; init; }

        /// <summary>
        /// The actual end time of the Work Order Operation.
        /// </summary>
        public DateTimeOffset? ActualEndTime { get; init; }

        /// <summary>
        /// TRUE if you want the Work Order Operation to take part in an automatic mechanism for status
        /// propagation in the context of the Work Order. FALSE otherwise.
        /// </summary>
        public bool? IsInExecutionPropagation { get; init; }

        /// <summary>
        /// The list of Work Order Operation Material Requirements to be added to the Work Order Operation.
        /// </summary>
        public List<ReferenceWorkOrderOperationMaterialRequirementParameterType>? WorkOrderOperationMaterialRequirements { get; init; }

        /// <summary>
        /// The list of Work Order Operation Material Requirements to be added to the Work Order Operation.
        /// Use this parameter to include also information such as the Usage and Direction of the Work Order
        /// Operation Material Requirement and optionally the BoM Item the Material belongs to.
        /// </summary>
        public List<ReferenceWorkOrderOperationMaterialRequirementExtendedParameterType>? WorkOrderOperationMaterialRequirementsExtended { get; init; }

        /// <summary>
        /// The list of Work Order Operation Actual Materials to be added to the Work Order Operation. Use
        /// this parameter to include also information such as the Usage and Direction of the Work Order
        /// Operation Actual Material and optionally the BoM Item the Material belongs to.
        /// </summary>
        public List<ReferenceWorkOrderOperationActualMaterialParameterType>? WorkOrderOperationActualMaterials { get; init; }

        /// <summary>
        /// The list of Work Order Operation Equipment Requirements to be added.
        /// </summary>
        public List<ReferenceWorkOrderOperationEquipmentRequirementParameterType>? WorkOrderOperationEquipmentRequirements { get; init; }

        /// <summary>
        /// The planned start time of the Work Order Operation.
        /// </summary>
        public DateTimeOffset? PlannedStartTime { get; init; }

        /// <summary>
        /// The planned end time of the Work Order Operation.
        /// </summary>
        public DateTimeOffset? PlannedEndTime { get; init; }

        /// <summary>
        /// TRUE to indicate that the Work Order Operation can be planned by an APS. FALSE otherwise.
        /// </summary>
        public bool? IsPlannable { get; init; }

        /// <summary>
        /// The estimated duration (in minutes) of the Work Order Operation.
        /// </summary>
        public int? EstimatedDuration { get; init; }

        /// <summary>
        /// The natural identifier of the Work Master Operation used as template for the Work Order Operation
        /// Maximum length: 255
        /// </summary>
        public string? WorkMasterOperationNId { get; init; }

        /// <summary>
        /// The identifier of Work Master whose operation has to be used as template for the Work Order
        /// Operation Maximum length: 255
        /// </summary>
        public string? SourceWorkMasterNId { get; init; }

        /// <summary>
        /// The revision of Work Master whose operation has to be used as template for the Work Order
        /// Operation Maximum length: 255
        /// </summary>
        public string? SourceWorkMasterRevision { get; init; }

        /// <summary>
        /// This is an optional parameter. If it is set to True, the command resets one or more properties of
        /// a Work Order Operation and its Work Order Operation Extended, when the property has been modified
        /// to empty. If the parameter is set to False, the command does not reset any property, even if it
        /// has been modified to empty.
        /// </summary>
        public bool? ResetProperty { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateWorkOrderOperationExtended.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the identifiers of the Work Order Operation Material Requirements that have been added
        /// to the Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationMaterialRequirementIds { get; init; }

        /// <summary>
        /// The list of the identifiers of the Work Order Operation Actual Materials that have been added to
        /// the Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationActualMaterialIds { get; init; }

        /// <summary>
        /// The list of primary key identifiers of the Work Order Operation Equipment Requirements that have
        /// been associated to the Work Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationEquipmentRequirementIds { get; init; }
    }
}
