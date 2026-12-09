using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Associates a list of MTUs and/or Material Lots and/or Material Tracking Unit Aggregates to a Work Order
/// Operation Material Requirement. The Command checks: If the Work Order Operation has any
/// Material?Requirement, if not Error? -10940 is returned. If there is at least one MTU to add , if not the
/// Command returns an empty list as an answer.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddMTUsToWorkOrderOperationMaterialRequirementV2
    : AppCommandBase<AddMTUsToWorkOrderOperationMaterialRequirementV2, AddMTUsToWorkOrderOperationMaterialRequirementV2.Request, AddMTUsToWorkOrderOperationMaterialRequirementV2.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddMTUsToWorkOrderOperationMaterialRequirementV2(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddMTUsToWorkOrderOperationMaterialRequirementV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderOperationMaterialRequirementId">
        /// The identifier of the Work Order Operation Material Requirement.
        /// </param>
        public Request(Guid workOrderOperationMaterialRequirementId)
        {
            WorkOrderOperationMaterialRequirementId = workOrderOperationMaterialRequirementId;
        }

        /// <summary>
        /// The identifier of the Work Order Operation Material Requirement.
        /// </summary>
        public Guid WorkOrderOperationMaterialRequirementId { get; }

        /// <summary>
        /// The list of MTUs and/or Material Lots to be associated to the Work Order Operation Material
        /// Requirement together with their material quantity.
        /// </summary>
        public List<MTUToWorkOrderOperationMaterialRequirement>? MTUsToWorkOrderOperationMaterialRequirement { get; init; }
    }

    /// <summary>
    /// The result returned by AddMTUsToWorkOrderOperationMaterialRequirementV2.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the identifiers of the Material Requirement MTUs that have been associated to the Work
        /// Order Operation Material Requirement.
        /// </summary>
        public List<Guid>? MTUToWorkOrderOperationMaterialRequirementIds { get; init; }
    }
}
