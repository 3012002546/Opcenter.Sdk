namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Adds a list of Parameter Requirements to a Work Order Operation, from a list of Catalog parameters. This
/// command creates Parameter Requirements where the values of the limits and tolerances are initiated as they
/// are provided to the command, even if they are expessed in percents. If you wish to assign the real values
/// of these limits and tolerances in the Parameter Requirements to be created, you must call another command;
/// AddParameterRequirementsToWorkOrderOperationFromCatalog. Checks if :
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddParameterRequirementsToWorkOrderOperationFromCatalog
    : AppCommandBase<AddParameterRequirementsToWorkOrderOperationFromCatalog, AddParameterRequirementsToWorkOrderOperationFromCatalog.Request, AddParameterRequirementsToWorkOrderOperationFromCatalog.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddParameterRequirementsToWorkOrderOperationFromCatalog(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddParameterRequirementsToWorkOrderOperationFromCatalog.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Work Order Operation.
        /// </param>
        /// <param name="processParameters">
        /// The list of the catalog parameters that must be added to the Work Order Operation
        /// </param>
        public Request(
            Guid id,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromCatalog> processParameters)
        {
            ArgumentNullException.ThrowIfNull(processParameters);

            Id = id;
            ProcessParameters = processParameters;
        }

        /// <summary>
        /// The identifier of the Work Order Operation.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The list of the catalog parameters that must be added to the Work Order Operation
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromCatalog> ProcessParameters { get; }
    }

    /// <summary>
    /// The result returned by AddParameterRequirementsToWorkOrderOperationFromCatalog.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifiers of the Work Order Operation Parameter Requirements that have been added.
        /// </summary>
        public List<Guid>? ParameterRequirementIds { get; init; }
    }
}
