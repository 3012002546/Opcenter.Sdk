using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Removes the link between the Operation and a list of Process Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DisassociateProcessDefinitionsFromOperation
    : AppCommandBase<DisassociateProcessDefinitionsFromOperation, DisassociateProcessDefinitionsFromOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateProcessDefinitionsFromOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateProcessDefinitionsFromOperation.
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
        /// The list of Process Definitions for which the link to the Operation must be removed. Each Process
        /// Definition is identified by its natural identifier and revision.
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
        /// The list of Process Definitions for which the link to the Operation must be removed. Each Process
        /// Definition is identified by its natural identifier and revision.
        /// </summary>
        public List<LinkToRevisonedEntity> ProcessDefinitions { get; }
    }
}
