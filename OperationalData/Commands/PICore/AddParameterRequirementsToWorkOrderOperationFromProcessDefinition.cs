namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Adds a list of Parameter Requirements to a Work Order Operation, taking them from a Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddParameterRequirementsToWorkOrderOperationFromProcessDefinition
    : AppCommandBase<AddParameterRequirementsToWorkOrderOperationFromProcessDefinition, AddParameterRequirementsToWorkOrderOperationFromProcessDefinition.Request, AddParameterRequirementsToWorkOrderOperationFromProcessDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddParameterRequirementsToWorkOrderOperationFromProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddParameterRequirementsToWorkOrderOperationFromProcessDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The key identifier of the Work Order Operation.
        /// </param>
        /// <param name="processParameters">
        /// The list of Parameter Requirements that must be added to the Work Order Operation.
        /// </param>
        public Request(
            Guid id,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromProcessDefinition> processParameters)
        {
            ArgumentNullException.ThrowIfNull(processParameters);

            Id = id;
            ProcessParameters = processParameters;
        }

        /// <summary>
        /// The key identifier of the Work Order Operation.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The list of Parameter Requirements that must be added to the Work Order Operation.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromProcessDefinition> ProcessParameters { get; }
    }

    /// <summary>
    /// The result returned by AddParameterRequirementsToWorkOrderOperationFromProcessDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifiers assigned to the Work Order Operation Parameter Requirements that have been
        /// added.
        /// </summary>
        public List<Guid>? ParameterRequirementIds { get; init; }
    }
}
