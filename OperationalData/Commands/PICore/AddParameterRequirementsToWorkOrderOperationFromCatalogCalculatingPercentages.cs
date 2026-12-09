namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Adds a list of Parameter Requirements to a Work Order Operation, from a list of Catalog parameters. If you
/// wish to assign the real values of these limits and tolerances in the Parameter Requirements to be created,
/// you must call another command; AddParameterRequirementsToWorkOrderOperationFromCatalog. This command takes
/// in account if the limits and tolerances are expressed in percents. If so, the values of the limits and
/// tolerances are calculated. They are of the same type than the Parameter Requirement. Their value is
/// calculated based on their percentage value of the Target Value. Checks if :
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddParameterRequirementsToWorkOrderOperationFromCatalogCalculatingPercentages
    : AppCommandBase<AddParameterRequirementsToWorkOrderOperationFromCatalogCalculatingPercentages, AddParameterRequirementsToWorkOrderOperationFromCatalogCalculatingPercentages.Request, AddParameterRequirementsToWorkOrderOperationFromCatalogCalculatingPercentages.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddParameterRequirementsToWorkOrderOperationFromCatalogCalculatingPercentages(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddParameterRequirementsToWorkOrderOperationFromCatalogCalculatingPercentages.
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
    /// The result returned by AddParameterRequirementsToWorkOrderOperationFromCatalogCalculatingPercentages.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifiers of the Work Order Operation Parameter Requirements that have been added.
        /// </summary>
        public List<Guid>? ParameterRequirementIds { get; init; }
    }
}
