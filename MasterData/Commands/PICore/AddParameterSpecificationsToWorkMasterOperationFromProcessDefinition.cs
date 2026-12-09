using Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Adds a set of Parameter Specifications to a Work Master Operation by copying all the parameters of a
/// Process Definition. You can override the target value of each parameter. This command creates one
/// Parameter Specification per Process Definition Parameter except if this Process Definition Parameter
/// resulted from importing a Catalog Parameter to the Process Definition. When importing a Catalog Parameter
/// in a Process Definition, a set of Process Definition parameters can be generated, representing the limits
/// and tolerances of the imported Catalog Parameter. If it is the case, this command creates only one
/// Parameter Specification that will be defined with the target values of the related Process Definition
/// parameters, each target value being either a limit or a tolerance of the Parameter Specification to be
/// created.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddParameterSpecificationsToWorkMasterOperationFromProcessDefinition
    : AppCommandBase<AddParameterSpecificationsToWorkMasterOperationFromProcessDefinition, AddParameterSpecificationsToWorkMasterOperationFromProcessDefinition.Request, AddParameterSpecificationsToWorkMasterOperationFromProcessDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddParameterSpecificationsToWorkMasterOperationFromProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddParameterSpecificationsToWorkMasterOperationFromProcessDefinition.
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
        /// The list of Parameter Specification that must be added to the Work Master Operation.
        /// </param>
        public Request(
            Guid workMasterOperationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.ParameterSpecificationFromProcessDefinition> parameterSpecifications)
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
        /// The list of Parameter Specification that must be added to the Work Master Operation.
        /// </summary>
        public List<ParameterSpecificationFromProcessDefinition> ParameterSpecifications { get; }
    }

    /// <summary>
    /// The result returned by AddParameterSpecificationsToWorkMasterOperationFromProcessDefinition.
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
