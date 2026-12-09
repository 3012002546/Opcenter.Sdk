namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Removes the association between one or more Process Context Definitions and a Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class DisassociateProcessContextDefinitionsFromProcessDefinition
    : AppCommandBase<DisassociateProcessContextDefinitionsFromProcessDefinition, DisassociateProcessContextDefinitionsFromProcessDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateProcessContextDefinitionsFromProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateProcessContextDefinitionsFromProcessDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="processDefinitionId">
        /// The primary key identifier of the Process Definition.
        /// </param>
        /// <param name="processContextDefinitionIds">
        /// List of primary key identifiers of the Process Context Definitions.
        /// </param>
        public Request(Guid processDefinitionId, List<Guid> processContextDefinitionIds)
        {
            ArgumentNullException.ThrowIfNull(processContextDefinitionIds);

            ProcessDefinitionId = processDefinitionId;
            ProcessContextDefinitionIds = processContextDefinitionIds;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition.
        /// </summary>
        public Guid ProcessDefinitionId { get; }

        /// <summary>
        /// List of primary key identifiers of the Process Context Definitions.
        /// </summary>
        public List<Guid> ProcessContextDefinitionIds { get; }
    }
}
