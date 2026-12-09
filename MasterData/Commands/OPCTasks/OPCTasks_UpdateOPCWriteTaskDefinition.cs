namespace Opcenter.Sdk.MasterData.Commands.OPCTasks;

/// <summary>
/// Updates an existing OPCTask Definition. If a new Automation Node Type is specified in input, the
/// parameters associated to the previously configured Automation Node Type are deleted.
/// </summary>
[OpcenterApp(OpcenterApps.OPCTasks)]
public sealed class OPCTasks_UpdateOPCWriteTaskDefinition
    : AppCommandBase<OPCTasks_UpdateOPCWriteTaskDefinition, OPCTasks_UpdateOPCWriteTaskDefinition.Request, OPCTasks_UpdateOPCWriteTaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public OPCTasks_UpdateOPCWriteTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for OPCTasks_UpdateOPCWriteTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Definition to be updated.
        /// </param>
        /// <param name="automationNodeTypeNId">
        /// The natural key identifier of the Automation Node Type. Maximum length: 255
        /// </param>
        public Request(Guid id, string automationNodeTypeNId)
        {
            ArgumentNullException.ThrowIfNull(automationNodeTypeNId);

            Id = id;
            AutomationNodeTypeNId = automationNodeTypeNId;
        }

        /// <summary>
        /// The primary key identifier of the Task Definition to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Task Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Task Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Automation Node Type. Maximum length: 255
        /// </summary>
        public string AutomationNodeTypeNId { get; }
    }

    /// <summary>
    /// The result returned by OPCTasks_UpdateOPCWriteTaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
