namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Adds a set of Parameter Specifications to a Work Master Operation by copying all the Parameters of a
/// Process Definition. This command creates one Parameter Specification per Process Definition Parameter
/// except if this Process Definition Parameter resulted from being imported from a Catalog Parameter, see the
/// description of the sub-command AddParameterSpecificationsToWorkMasterOperationFromProcessDefinition. The
/// command checks:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddAllParameterSpecificationsToWorkMasterOperationFromProcessDefinition
    : AppCommandBase<AddAllParameterSpecificationsToWorkMasterOperationFromProcessDefinition, AddAllParameterSpecificationsToWorkMasterOperationFromProcessDefinition.Request, AddAllParameterSpecificationsToWorkMasterOperationFromProcessDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddAllParameterSpecificationsToWorkMasterOperationFromProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddAllParameterSpecificationsToWorkMasterOperationFromProcessDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterOperationId">
        /// The primary key identifier of the Work Master Operation.
        /// </param>
        /// <param name="processDefinitionNId">
        /// The natural identifier of the Process Definition. Maximum length: 255
        /// </param>
        public Request(Guid workMasterOperationId, string processDefinitionNId)
        {
            ArgumentNullException.ThrowIfNull(processDefinitionNId);

            WorkMasterOperationId = workMasterOperationId;
            ProcessDefinitionNId = processDefinitionNId;
        }

        /// <summary>
        /// The primary key identifier of the Work Master Operation.
        /// </summary>
        public Guid WorkMasterOperationId { get; }

        /// <summary>
        /// The natural identifier of the Process Definition. Maximum length: 255
        /// </summary>
        public string ProcessDefinitionNId { get; }

        /// <summary>
        /// The revision of the Process Definition. If this field is empty, the current revision of the
        /// Process Definition is used. Maximum length: 128.
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }
    }

    /// <summary>
    /// The result returned by AddAllParameterSpecificationsToWorkMasterOperationFromProcessDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the primary key identifiers that have been assigned to the Parameter Specifications,
        /// which have been added.
        /// </summary>
        public List<Guid>? ParameterSpecificationIds { get; init; }
    }
}
