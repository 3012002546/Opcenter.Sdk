using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Disassociates the Process Definition from an Inspection Operation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DisassociateProcessDefinitionFromInspectionOperation
    : AppCommandBase<DisassociateProcessDefinitionFromInspectionOperation, DisassociateProcessDefinitionFromInspectionOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateProcessDefinitionFromInspectionOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateProcessDefinitionFromInspectionOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionOperationId">
        /// Identifier of the Inspection Operation.
        /// </param>
        /// <param name="processDefinition">
        /// The combination of natural identifier and revision of Process Definition stored in Parameter Type
        /// LinkToRevisonedEntity.
        /// </param>
        public Request(
            Guid inspectionOperationId,
            Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkToRevisonedEntity processDefinition)
        {
            ArgumentNullException.ThrowIfNull(processDefinition);

            InspectionOperationId = inspectionOperationId;
            ProcessDefinition = processDefinition;
        }

        /// <summary>
        /// Identifier of the Inspection Operation.
        /// </summary>
        public Guid InspectionOperationId { get; }

        /// <summary>
        /// The combination of natural identifier and revision of Process Definition stored in Parameter Type
        /// LinkToRevisonedEntity.
        /// </summary>
        public LinkToRevisonedEntity ProcessDefinition { get; }
    }
}
