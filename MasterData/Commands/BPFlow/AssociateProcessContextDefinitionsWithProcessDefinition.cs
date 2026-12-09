namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Associates a Process Definition to a list of Process Context Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class AssociateProcessContextDefinitionsWithProcessDefinition
    : AppCommandBase<AssociateProcessContextDefinitionsWithProcessDefinition, AssociateProcessContextDefinitionsWithProcessDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateProcessContextDefinitionsWithProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateProcessContextDefinitionsWithProcessDefinition.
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
        /// List of primary key identifiers of the Process Context Definitions associated to the Process
        /// Definition.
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
        /// List of primary key identifiers of the Process Context Definitions associated to the Process
        /// Definition.
        /// </summary>
        public List<Guid> ProcessContextDefinitionIds { get; }
    }
}
