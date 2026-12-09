namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Associates a Work Order Operation to one or more Process Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateManualProcessDefinitionsWithWorkOrderOperation
    : AppCommandBase<AssociateManualProcessDefinitionsWithWorkOrderOperation, AssociateManualProcessDefinitionsWithWorkOrderOperation.Request, AssociateManualProcessDefinitionsWithWorkOrderOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateManualProcessDefinitionsWithWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateManualProcessDefinitionsWithWorkOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderOperationId">
        /// The primary key identifier of the Work Order Operation.
        /// </param>
        /// <param name="processDefinitions">
        /// The list of Process Definitions that must be associated to the selected Work Order Operation. Each
        /// Process Definition is identified by its natural identifier and revision. The revision field can be
        /// empty and the current revision of the Process Definition will be used, when required.
        /// </param>
        public Request(
            Guid workOrderOperationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkToRevisonedEntity> processDefinitions)
        {
            ArgumentNullException.ThrowIfNull(processDefinitions);

            WorkOrderOperationId = workOrderOperationId;
            ProcessDefinitions = processDefinitions;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Operation.
        /// </summary>
        public Guid WorkOrderOperationId { get; }

        /// <summary>
        /// The list of Process Definitions that must be associated to the selected Work Order Operation. Each
        /// Process Definition is identified by its natural identifier and revision. The revision field can be
        /// empty and the current revision of the Process Definition will be used, when required.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkToRevisonedEntity> ProcessDefinitions { get; }
    }

    /// <summary>
    /// The result returned by AssociateManualProcessDefinitionsWithWorkOrderOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifiers of the Process Definition associated with the Work Order
        /// Operation
        /// </summary>
        public List<Guid>? ProcessDefinitionIds { get; init; }
    }
}
