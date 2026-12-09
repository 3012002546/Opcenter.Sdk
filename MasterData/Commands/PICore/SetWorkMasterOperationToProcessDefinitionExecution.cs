using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Sets the IsForManualExecution property of the WorkMasterOperationToProcessDefinition entity.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class SetWorkMasterOperationToProcessDefinitionExecution
    : AppCommandBase<SetWorkMasterOperationToProcessDefinitionExecution, SetWorkMasterOperationToProcessDefinitionExecution.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkMasterOperationToProcessDefinitionExecution(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkMasterOperationToProcessDefinitionExecution.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="isForManualExecution">
        /// Specifies whether the Process Definitions must be executed manually and not automatically.
        /// </param>
        /// <param name="workMasterOperationId">
        /// The primary key identifier of the Work Master Operation.
        /// </param>
        /// <param name="processDefinition">
        /// The Process Definitions that must be modified in the selected Work Master Operation. Each Process
        /// Definition is identified by its Natural Identifier and Revision. If the Revision field is empty,
        /// the current Revision of the Process Definition is used instead.
        /// </param>
        public Request(
            bool isForManualExecution,
            Guid workMasterOperationId,
            Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkToRevisonedEntity processDefinition)
        {
            ArgumentNullException.ThrowIfNull(processDefinition);

            IsForManualExecution = isForManualExecution;
            WorkMasterOperationId = workMasterOperationId;
            ProcessDefinition = processDefinition;
        }

        /// <summary>
        /// Specifies whether the Process Definitions must be executed manually and not automatically.
        /// </summary>
        public bool IsForManualExecution { get; }

        /// <summary>
        /// The primary key identifier of the Work Master Operation.
        /// </summary>
        public Guid WorkMasterOperationId { get; }

        /// <summary>
        /// The Process Definitions that must be modified in the selected Work Master Operation. Each Process
        /// Definition is identified by its Natural Identifier and Revision. If the Revision field is empty,
        /// the current Revision of the Process Definition is used instead.
        /// </summary>
        public LinkToRevisonedEntity ProcessDefinition { get; }
    }
}
