using Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Adds a set of process Parameters, taken from the Catalog, to a Work Master Header. For each given
/// Parameter, it is possible to override the Target Value. The Command checks:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddProcessParametersToWorkMasterHeader
    : AppCommandBase<AddProcessParametersToWorkMasterHeader, AddProcessParametersToWorkMasterHeader.Request, AddProcessParametersToWorkMasterHeader.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddProcessParametersToWorkMasterHeader(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddProcessParametersToWorkMasterHeader.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterId">
        /// The primary key identifier of the Work Master.
        /// </param>
        public Request(Guid workMasterId)
        {
            WorkMasterId = workMasterId;
        }

        /// <summary>
        /// The primary key identifier of the Work Master.
        /// </summary>
        public Guid WorkMasterId { get; }

        /// <summary>
        /// The list of process parameters to be added to the Work Master in order to build the Work Master
        /// Header information.
        /// </summary>
        public List<WorkMasterCatalogueParameter>? ProcessParameters { get; init; }
    }

    /// <summary>
    /// The result returned by AddProcessParametersToWorkMasterHeader.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifiers of the parameters that have been added to the Work Master Header.
        /// </summary>
        public List<Guid>? ProcessParameterIds { get; init; }
    }
}
