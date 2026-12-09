namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Associates the Inspection Master Plan to a Work Master.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateInspectionMasterPlanWithWorkMaster
    : AppCommandBase<AssociateInspectionMasterPlanWithWorkMaster, AssociateInspectionMasterPlanWithWorkMaster.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateInspectionMasterPlanWithWorkMaster(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateInspectionMasterPlanWithWorkMaster.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterId">
        /// The natural identifier of the Work Master.
        /// </param>
        /// <param name="inspectionMasterPlanNId">
        /// The natural identifier of the Inspection Master Plan. Maximum length: 255
        /// </param>
        /// <param name="inspectionMasterPlanRevision">
        /// The Revision of the Inspection Master Plan. Maximum length: 255
        /// </param>
        public Request(Guid workMasterId, string inspectionMasterPlanNId, string inspectionMasterPlanRevision)
        {
            ArgumentNullException.ThrowIfNull(inspectionMasterPlanNId);
            ArgumentNullException.ThrowIfNull(inspectionMasterPlanRevision);

            WorkMasterId = workMasterId;
            InspectionMasterPlanNId = inspectionMasterPlanNId;
            InspectionMasterPlanRevision = inspectionMasterPlanRevision;
        }

        /// <summary>
        /// The natural identifier of the Work Master.
        /// </summary>
        public Guid WorkMasterId { get; }

        /// <summary>
        /// The natural identifier of the Inspection Master Plan. Maximum length: 255
        /// </summary>
        public string InspectionMasterPlanNId { get; }

        /// <summary>
        /// The Revision of the Inspection Master Plan. Maximum length: 255
        /// </summary>
        public string InspectionMasterPlanRevision { get; }
    }
}
