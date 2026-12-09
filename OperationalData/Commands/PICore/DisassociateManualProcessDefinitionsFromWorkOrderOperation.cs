namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Removes the link between the Work Order Operation and one or more Process Definitions. The command may
/// return the following error codes, if some checks on input parameters fail:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DisassociateManualProcessDefinitionsFromWorkOrderOperation
    : AppCommandBase<DisassociateManualProcessDefinitionsFromWorkOrderOperation, DisassociateManualProcessDefinitionsFromWorkOrderOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateManualProcessDefinitionsFromWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateManualProcessDefinitionsFromWorkOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workOrderOperationId">
        /// -
        /// </param>
        /// <param name="processDefinitions">
        /// The list of Process Definitions for which the link to the Work Order Operation must be removed.
        /// Each Process Definition is identified by its natural identifier and revision.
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
        /// -
        /// </summary>
        public Guid WorkOrderOperationId { get; }

        /// <summary>
        /// The list of Process Definitions for which the link to the Work Order Operation must be removed.
        /// Each Process Definition is identified by its natural identifier and revision.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkToRevisonedEntity> ProcessDefinitions { get; }
    }
}
