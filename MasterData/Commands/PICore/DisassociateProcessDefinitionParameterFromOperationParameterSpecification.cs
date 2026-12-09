namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Removes the associations of the Process Definition Parameter to the Operation Parameter Specification.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DisassociateProcessDefinitionParameterFromOperationParameterSpecification
    : AppCommandBase<DisassociateProcessDefinitionParameterFromOperationParameterSpecification, DisassociateProcessDefinitionParameterFromOperationParameterSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateProcessDefinitionParameterFromOperationParameterSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateProcessDefinitionParameterFromOperationParameterSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key of the Operation Parameter Specification.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key of the Operation Parameter Specification.
        /// </summary>
        public Guid Id { get; }
    }
}
