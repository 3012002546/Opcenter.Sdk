namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Removes the association between one or more Task Context Definitions and a Task Definition.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class DisassociateTaskContextDefinitionsFromTaskDefinition
    : AppCommandBase<DisassociateTaskContextDefinitionsFromTaskDefinition, DisassociateTaskContextDefinitionsFromTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateTaskContextDefinitionsFromTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateTaskContextDefinitionsFromTaskDefinition.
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
        /// List of primary key identifiers of the Task Context Definitions.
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
        /// List of primary key identifiers of the Task Context Definitions.
        /// </summary>
        public List<Guid> TaskContextDefinitionIds { get; }
    }
}
