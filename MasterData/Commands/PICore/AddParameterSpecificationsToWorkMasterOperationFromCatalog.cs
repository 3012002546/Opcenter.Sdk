using Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Adds a set of Parameter Specifications to the Work Master Operation given as input, from a set of Catalog
/// parameters. The argument ParameterSpecifcations is a collection of ParameterSpecificationFromCatalog. This
/// Parameter Type has a property ParameterNId that is the natural identifier of a Catalog Parameter. The
/// Parameter Specifications can inherit the same property values than the respective Catalog Parameters. In
/// which case, simply fill the ParameterNId of each element of ParameterSpecifcations list. If you want to
/// override a Catalaog Parameter property, fill the necessary property of the respective
/// ParameterSpecificationFromCatalog element. Checks if the given WorkMasterOperationId exists, otherwise it
/// throws the error 10300. Checks if the Work Master associated to the given Work Master Operation Parameter
/// Specification is not locked, otherwise it throws the error 10813. The command performs a serie of controls
/// on thecontent of ParamerSpecifications. If one control fails, the command is cancelled for all parameters:
/// no Parameter Specificaiton will be added. For each element of ParameterSpecifcations list:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddParameterSpecificationsToWorkMasterOperationFromCatalog
    : AppCommandBase<AddParameterSpecificationsToWorkMasterOperationFromCatalog, AddParameterSpecificationsToWorkMasterOperationFromCatalog.Request, AddParameterSpecificationsToWorkMasterOperationFromCatalog.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddParameterSpecificationsToWorkMasterOperationFromCatalog(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddParameterSpecificationsToWorkMasterOperationFromCatalog.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterOperationId">
        /// The primary key identifier of the Work Master Operation.
        /// </param>
        /// <param name="parameterSpecifications">
        /// The list of process parameters to be added to the Work Master Operation.
        /// </param>
        public Request(
            Guid workMasterOperationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromCatalog> parameterSpecifications)
        {
            ArgumentNullException.ThrowIfNull(parameterSpecifications);

            WorkMasterOperationId = workMasterOperationId;
            ParameterSpecifications = parameterSpecifications;
        }

        /// <summary>
        /// The primary key identifier of the Work Master Operation.
        /// </summary>
        public Guid WorkMasterOperationId { get; }

        /// <summary>
        /// The list of process parameters to be added to the Work Master Operation.
        /// </summary>
        public List<ParameterSpecificationFromCatalog> ParameterSpecifications { get; }
    }

    /// <summary>
    /// The result returned by AddParameterSpecificationsToWorkMasterOperationFromCatalog.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the primary key idendifiers of the parameters that have been added to the Work Master
        /// Operation.
        /// </summary>
        public List<Guid>? ParameterSpecificationIds { get; init; }
    }
}
