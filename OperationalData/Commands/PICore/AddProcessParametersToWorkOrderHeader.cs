namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Adds a list of process parameters, taken from the catalog, to a Work Order Header. It is possible to
/// override each parameter target value.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddProcessParametersToWorkOrderHeader
    : AppCommandBase<AddProcessParametersToWorkOrderHeader, AddProcessParametersToWorkOrderHeader.Request, AddProcessParametersToWorkOrderHeader.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddProcessParametersToWorkOrderHeader(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddProcessParametersToWorkOrderHeader.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Work Order.
        /// </param>
        /// <param name="processParameters">
        /// The list of the catalog parameters that must be added to the Work Order Header.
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
        /// The identifier of the Work Order.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The list of the catalog parameters that must be added to the Work Order Header.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromCatalog> ProcessParameters { get; }
    }

    /// <summary>
    /// The result returned by AddProcessParametersToWorkOrderHeader.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifiers of the Work Order Header Parameters that have been added.
        /// </summary>
        public List<Guid>? ProcessParameterIds { get; init; }
    }
}
