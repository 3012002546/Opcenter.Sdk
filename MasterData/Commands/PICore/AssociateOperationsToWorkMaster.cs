using Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Creates one or more Work Master Operations, specifying the referenced Operations, and associates them to
/// the Work Master provided in input.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateOperationsToWorkMaster
    : AppCommandBase<AssociateOperationsToWorkMaster, AssociateOperationsToWorkMaster.Request, AssociateOperationsToWorkMaster.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateOperationsToWorkMaster(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateOperationsToWorkMaster.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterId">
        /// The primary key identifier of the Work Master.
        /// </param>
        /// <param name="workMasterOperations">
        /// Creates one or more Work Master Operations, specifying the referenced Operations, and associates
        /// them to the Work Master given in input.
        /// </param>
        public Request(
            Guid workMasterId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts.WorkMasterOperationToOperation> workMasterOperations)
        {
            ArgumentNullException.ThrowIfNull(workMasterOperations);

            WorkMasterId = workMasterId;
            WorkMasterOperations = workMasterOperations;
        }

        /// <summary>
        /// The primary key identifier of the Work Master.
        /// </summary>
        public Guid WorkMasterId { get; }

        /// <summary>
        /// Creates one or more Work Master Operations, specifying the referenced Operations, and associates
        /// them to the Work Master given in input.
        /// </summary>
        public List<WorkMasterOperationToOperation> WorkMasterOperations { get; }
    }

    /// <summary>
    /// The result returned by AssociateOperationsToWorkMaster.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifiers of the Work Master Operations that have been created.
        /// </summary>
        public List<Guid>? WorkMasterOperationIds { get; init; }
    }
}
