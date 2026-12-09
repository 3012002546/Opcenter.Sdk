namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Associates, to the specified Work Order Operation, the list of Actual Materials that will be used during
/// its execution, based on the Material Requirements already associated to the same Work Order Operation.
/// About the Work Order Operation, the command checks:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationActualMaterialsByMaterialRequirements
    : AppCommandBase<AddWorkOrderOperationActualMaterialsByMaterialRequirements, AddWorkOrderOperationActualMaterialsByMaterialRequirements.Request, AddWorkOrderOperationActualMaterialsByMaterialRequirements.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationActualMaterialsByMaterialRequirements(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationActualMaterialsByMaterialRequirements.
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
    }

    /// <summary>
    /// The result returned by AddWorkOrderOperationActualMaterialsByMaterialRequirements.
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
