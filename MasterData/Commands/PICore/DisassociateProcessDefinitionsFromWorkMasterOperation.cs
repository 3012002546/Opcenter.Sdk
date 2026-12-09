using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Removes the link between the Work Master Operation and one or more Process Definitions. The command may
/// return the following error codes, if some checks on input parameters fail:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DisassociateProcessDefinitionsFromWorkMasterOperation
    : AppCommandBase<DisassociateProcessDefinitionsFromWorkMasterOperation, DisassociateProcessDefinitionsFromWorkMasterOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateProcessDefinitionsFromWorkMasterOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateProcessDefinitionsFromWorkMasterOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterOperationId">
        /// -
        /// </param>
        /// <param name="processDefinitions">
        /// The list of Process Definitions for which the link to the Work Master Operation must be removed.
        /// Each Process Definition is identified by its natural identifier and revision.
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
        /// -
        /// </summary>
        public Guid WorkMasterOperationId { get; }

        /// <summary>
        /// The list of Process Definitions for which the link to the Work Master Operation must be removed.
        /// Each Process Definition is identified by its natural identifier and revision.
        /// </summary>
        public List<LinkToRevisonedEntity> ProcessDefinitions { get; }
    }
}
