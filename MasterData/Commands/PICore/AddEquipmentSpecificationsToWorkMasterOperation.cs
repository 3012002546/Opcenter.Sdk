using Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Adds a set of Equipment Specifications to the selected Work Master Operation
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddEquipmentSpecificationsToWorkMasterOperation
    : AppCommandBase<AddEquipmentSpecificationsToWorkMasterOperation, AddEquipmentSpecificationsToWorkMasterOperation.Request, AddEquipmentSpecificationsToWorkMasterOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddEquipmentSpecificationsToWorkMasterOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddEquipmentSpecificationsToWorkMasterOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterOperationId">
        /// The primary key identifier of the Work Master Operation to which the Equipment Specifications must
        /// be added.
        /// </param>
        /// <param name="equipmentSpecifications">
        /// The list of Equipment Specifications that must be added to the Work Master Operation.
        /// </param>
        public Request(
            Guid workMasterOperationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.EquipmentSpecification> equipmentSpecifications)
        {
            ArgumentNullException.ThrowIfNull(equipmentSpecifications);

            WorkMasterOperationId = workMasterOperationId;
            EquipmentSpecifications = equipmentSpecifications;
        }

        /// <summary>
        /// The primary key identifier of the Work Master Operation to which the Equipment Specifications must
        /// be added.
        /// </summary>
        public Guid WorkMasterOperationId { get; }

        /// <summary>
        /// The list of Equipment Specifications that must be added to the Work Master Operation.
        /// </summary>
        public List<EquipmentSpecification> EquipmentSpecifications { get; }
    }

    /// <summary>
    /// The result returned by AddEquipmentSpecificationsToWorkMasterOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the primary key identifiers that have been assigned to the Equipment Specifications.
        /// </summary>
        public List<Guid>? EquipmentSpecificationIds { get; init; }
    }
}
