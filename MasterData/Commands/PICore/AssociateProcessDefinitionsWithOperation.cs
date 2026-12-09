using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Associates an Operation to one or more Process Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateProcessDefinitionsWithOperation
    : AppCommandBase<AssociateProcessDefinitionsWithOperation, AssociateProcessDefinitionsWithOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateProcessDefinitionsWithOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateProcessDefinitionsWithOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="operationId">
        /// The primary key identifier of the Operation.
        /// </param>
        /// <param name="processDefinitions">
        /// The list of Process Definitions that are linked to the selected Operation. Each Process Definition
        /// is identified by its natural identifier and revision. The revision field can be empty and the
        /// current revision of the Process Definition will be used, when required.
        /// </param>
        public Request(
            Guid operationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkToRevisonedEntity> processDefinitions)
        {
            ArgumentNullException.ThrowIfNull(processDefinitions);

            OperationId = operationId;
            ProcessDefinitions = processDefinitions;
        }

        /// <summary>
        /// The primary key identifier of the Operation.
        /// </summary>
        public Guid OperationId { get; }

        /// <summary>
        /// The list of Process Definitions that are linked to the selected Operation. Each Process Definition
        /// is identified by its natural identifier and revision. The revision field can be empty and the
        /// current revision of the Process Definition will be used, when required.
        /// </summary>
        public List<LinkToRevisonedEntity> ProcessDefinitions { get; }
    }
}
