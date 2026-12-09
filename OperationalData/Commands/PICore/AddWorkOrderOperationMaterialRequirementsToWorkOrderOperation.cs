using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Associates, to the specified Work Order Operation, the list of Material Requirements that will be used
/// during the operation execution.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationMaterialRequirementsToWorkOrderOperation
    : AppCommandBase<AddWorkOrderOperationMaterialRequirementsToWorkOrderOperation, AddWorkOrderOperationMaterialRequirementsToWorkOrderOperation.Request, AddWorkOrderOperationMaterialRequirementsToWorkOrderOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationMaterialRequirementsToWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationMaterialRequirementsToWorkOrderOperation.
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
        /// The list of Work Order Operation Material Requirements to be added.
        /// </summary>
        public List<ReferenceWorkOrderOperationMaterialRequirementExtendedParameterType>? WorkOrderOperationMaterialRequirements { get; init; }

        /// <summary>
        /// The quantity of Material used as denominator in the quantity ratio calculation in terms of value
        /// and Unit of Measure.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? ReferenceQuantity { get; init; }

        /// <summary>
        /// The quantity of Material of the Work Order in terms of value and Unit of Measure.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? WorkOrderQuantity { get; init; }

        /// <summary>
        /// The value of the ratio for material rescaling.
        /// </summary>
        public decimal? ScalingRatio { get; init; }

        /// <summary>
        /// This field can be used to customize the command.
        /// </summary>
        public CommandContext? Context { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsCommandCalledFromCreateWorkOrder { get; init; }
    }

    /// <summary>
    /// The result returned by AddWorkOrderOperationMaterialRequirementsToWorkOrderOperation.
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
