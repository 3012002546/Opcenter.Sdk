using Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Adds a list of Operation Material Specifications to the Work Master Operation. The Material data are taken
/// from the BoM that is given as input.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddMaterialSpecificationsToWorkMasterOperationFromBoM
    : AppCommandBase<AddMaterialSpecificationsToWorkMasterOperationFromBoM, AddMaterialSpecificationsToWorkMasterOperationFromBoM.Request, AddMaterialSpecificationsToWorkMasterOperationFromBoM.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddMaterialSpecificationsToWorkMasterOperationFromBoM(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddMaterialSpecificationsToWorkMasterOperationFromBoM.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterOperationId">
        /// The primary key identifier of the Work Master Operation.
        /// </param>
        /// <param name="materialSpecifications">
        /// The list of Material Specifications that must be added to the Work Master Operation.
        /// </param>
        public Request(
            Guid workMasterOperationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.MaterialSpecificationFromBoM> materialSpecifications)
        {
            ArgumentNullException.ThrowIfNull(materialSpecifications);

            WorkMasterOperationId = workMasterOperationId;
            MaterialSpecifications = materialSpecifications;
        }

        /// <summary>
        /// The primary key identifier of the Work Master Operation.
        /// </summary>
        public Guid WorkMasterOperationId { get; }

        /// <summary>
        /// The list of Material Specifications that must be added to the Work Master Operation.
        /// </summary>
        public List<MaterialSpecificationFromBoM> MaterialSpecifications { get; }
    }

    /// <summary>
    /// The result returned by AddMaterialSpecificationsToWorkMasterOperationFromBoM.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifiers of the Operation Material Specifications that have been added.
        /// </summary>
        public List<Guid>? MaterialSpecificationIds { get; init; }
    }
}
