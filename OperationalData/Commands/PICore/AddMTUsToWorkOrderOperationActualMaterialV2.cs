using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Associates a list of MTUs and/or Material Lots and/or Material Tracking Unit Aggregates to a Work Order
/// Operation Actual Material. The Command checks: If the Work Order Operation has any Actual Material, if not
/// Error -10940 is returned. If there is at least one MTU to add , if not the Command returns an empty list
/// as an answer.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddMTUsToWorkOrderOperationActualMaterialV2
    : AppCommandBase<AddMTUsToWorkOrderOperationActualMaterialV2, AddMTUsToWorkOrderOperationActualMaterialV2.Request, AddMTUsToWorkOrderOperationActualMaterialV2.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddMTUsToWorkOrderOperationActualMaterialV2(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddMTUsToWorkOrderOperationActualMaterialV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderOperationActualMaterialId">
        /// The identifier of the Work Order Operation Actual Material.
        /// </param>
        public Request(Guid workOrderOperationActualMaterialId)
        {
            WorkOrderOperationActualMaterialId = workOrderOperationActualMaterialId;
        }

        /// <summary>
        /// The identifier of the Work Order Operation Actual Material.
        /// </summary>
        public Guid WorkOrderOperationActualMaterialId { get; }

        /// <summary>
        /// The list of MTUs and/or Material Lots to be associated to the Work Order Operation Actual Material
        /// together with their material quantity.
        /// </summary>
        public List<MTUToWorkOrderOperationActualMaterial>? MTUsToWorkOrderOperationActualMaterial { get; init; }
    }

    /// <summary>
    /// The result returned by AddMTUsToWorkOrderOperationActualMaterialV2.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the identifiers of the Material Requirement MTUs that have been added to the Work
        /// Order Operation Actual Material.
        /// </summary>
        public List<Guid>? MTUToWorkOrderOperationActualMaterialIds { get; init; }
    }
}
