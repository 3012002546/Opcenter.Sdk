using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Associates a Work Master Operation to one or more Process Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateProcessDefinitionsWithWorkMasterOperation
    : AppCommandBase<AssociateProcessDefinitionsWithWorkMasterOperation, AssociateProcessDefinitionsWithWorkMasterOperation.Request, AssociateProcessDefinitionsWithWorkMasterOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateProcessDefinitionsWithWorkMasterOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateProcessDefinitionsWithWorkMasterOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterOperationId">
        /// The primary key identifier of the Work Master Operation.
        /// </param>
        /// <param name="processDefinitions">
        /// The list of Process Definitions that must be associated to the selected Work Master Operation.
        /// Each Process Definition is identified by its natural identifier and revision. The revision field
        /// can be empty and the current revision of the Process Definition will be used, when required.
        /// </param>
        public Request(
            Guid workMasterOperationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkToRevisonedEntity> processDefinitions)
        {
            ArgumentNullException.ThrowIfNull(processDefinitions);

            WorkMasterOperationId = workMasterOperationId;
            ProcessDefinitions = processDefinitions;
        }

        /// <summary>
        /// The primary key identifier of the Work Master Operation.
        /// </summary>
        public Guid WorkMasterOperationId { get; }

        /// <summary>
        /// The list of Process Definitions that must be associated to the selected Work Master Operation.
        /// Each Process Definition is identified by its natural identifier and revision. The revision field
        /// can be empty and the current revision of the Process Definition will be used, when required.
        /// </summary>
        public List<LinkToRevisonedEntity> ProcessDefinitions { get; }

        /// <summary>
        /// Specifies whether the ProcessDefinitions should be treated as manual and not executed
        /// automatically
        /// </summary>
        public bool? IsForManualExecution { get; init; }
    }

    /// <summary>
    /// The result returned by AssociateProcessDefinitionsWithWorkMasterOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifiers of the Process Definition associated with the Work Master
        /// Operation
        /// </summary>
        public List<Guid>? ProcessDefinitionIds { get; init; }
    }
}
