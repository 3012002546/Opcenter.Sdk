using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Checks if the Work Order Operation is already associated with an Actual Material with the same NId,
/// Revision and Sequence of the Material that is going to be added as Material actually in use.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationActualMaterialsToWorkOrderOperation
    : AppCommandBase<AddWorkOrderOperationActualMaterialsToWorkOrderOperation, AddWorkOrderOperationActualMaterialsToWorkOrderOperation.Request, AddWorkOrderOperationActualMaterialsToWorkOrderOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationActualMaterialsToWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationActualMaterialsToWorkOrderOperation.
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
        /// The list of Work Order Operation Actual Materials to be associated.
        /// </summary>
        public List<ReferenceWorkOrderOperationActualMaterialParameterType>? WorkOrderOperationActualMaterials { get; init; }
    }

    /// <summary>
    /// The result returned by AddWorkOrderOperationActualMaterialsToWorkOrderOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifier of the Actual Materials that have been associated to the Work
        /// Order Operation.
        /// </summary>
        public List<Guid>? WorkOrderOperationActualMaterialIds { get; init; }
    }
}
