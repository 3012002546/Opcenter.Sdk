namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Assaigns a Process Definition Parameter to an Operation Parameter Specification
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateProcessDefinitionParameterWithOperationParameterSpecification
    : AppCommandBase<AssociateProcessDefinitionParameterWithOperationParameterSpecification, AssociateProcessDefinitionParameterWithOperationParameterSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateProcessDefinitionParameterWithOperationParameterSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateProcessDefinitionParameterWithOperationParameterSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key of the Operation Parameter Specification.
        /// </param>
        /// <param name="processDefinitionNId">
        /// The natural identifier of the Process Definition. Maximum length: 255
        /// </param>
        /// <param name="processDefinitionParameterNId">
        /// The natural identifier of the Process Definition Parameter that must be assigned to the Operation
        /// Parameter Specification. Maximum length: 255
        /// </param>
        public Request(Guid id, string processDefinitionNId, string processDefinitionParameterNId)
        {
            ArgumentNullException.ThrowIfNull(processDefinitionNId);
            ArgumentNullException.ThrowIfNull(processDefinitionParameterNId);

            Id = id;
            ProcessDefinitionNId = processDefinitionNId;
            ProcessDefinitionParameterNId = processDefinitionParameterNId;
        }

        /// <summary>
        /// The primary key of the Operation Parameter Specification.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural identifier of the Process Definition. Maximum length: 255
        /// </summary>
        public string ProcessDefinitionNId { get; }

        /// <summary>
        /// The revision of the Process Definition. If this field is empty, the current revision of the
        /// Process Definition is used. Maximum length: 128.
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// The natural identifier of the Process Definition Parameter that must be assigned to the Operation
        /// Parameter Specification. Maximum length: 255
        /// </summary>
        public string ProcessDefinitionParameterNId { get; }
    }
}
