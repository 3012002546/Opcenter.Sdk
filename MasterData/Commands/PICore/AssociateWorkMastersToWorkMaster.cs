using Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Creates one or more Work Master Operations, specifying the referenced Work Masters, and associates them to
/// the Work Master provided in input.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateWorkMastersToWorkMaster
    : AppCommandBase<AssociateWorkMastersToWorkMaster, AssociateWorkMastersToWorkMaster.Request, AssociateWorkMastersToWorkMaster.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateWorkMastersToWorkMaster(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateWorkMastersToWorkMaster.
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
        /// The list contains the identifiers of the Work Masters that are referenced by the Work Master
        /// Operations.
        /// </summary>
        public List<WorkMasterOperationToWorkMaster>? WorkMasterOperations { get; init; }
    }

    /// <summary>
    /// The result returned by AssociateWorkMastersToWorkMaster.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifiers of the Work Master Operations that have been created.
        /// </summary>
        public List<Guid>? WorkMasterOperationIds { get; init; }
    }
}
