namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Associates a Task Definition to a list of Task Context Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class AssociateTaskContextDefinitionsWithTaskDefinition
    : AppCommandBase<AssociateTaskContextDefinitionsWithTaskDefinition, AssociateTaskContextDefinitionsWithTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateTaskContextDefinitionsWithTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateTaskContextDefinitionsWithTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskDefinitionId">
        /// The primary key identifier of the Task Definition.
        /// </param>
        /// <param name="taskContextDefinitionIds">
        /// List of primary key identifiers of the Task Context Definitions associated to the Task Definition.
        /// </param>
        public Request(Guid taskDefinitionId, List<Guid> taskContextDefinitionIds)
        {
            ArgumentNullException.ThrowIfNull(taskContextDefinitionIds);

            TaskDefinitionId = taskDefinitionId;
            TaskContextDefinitionIds = taskContextDefinitionIds;
        }

        /// <summary>
        /// The primary key identifier of the Task Definition.
        /// </summary>
        public Guid TaskDefinitionId { get; }

        /// <summary>
        /// List of primary key identifiers of the Task Context Definitions associated to the Task Definition.
        /// </summary>
        public List<Guid> TaskContextDefinitionIds { get; }
    }
}
