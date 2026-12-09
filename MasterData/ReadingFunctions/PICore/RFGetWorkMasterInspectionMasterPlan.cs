namespace Opcenter.Sdk.MasterData.ReadingFunctions.PICore;

/// <summary>
/// Fetches the details of the Inspection Master Plan associated with the Work Master.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RFGetWorkMasterInspectionMasterPlan
    : ReadingFunctionBase<RFGetWorkMasterInspectionMasterPlan, RFGetWorkMasterInspectionMasterPlan.Request, RFGetWorkMasterInspectionMasterPlan.Response>
{
    private RFGetWorkMasterInspectionMasterPlan()
    {
    }

    /// <summary>
    /// Input parameters for RFGetWorkMasterInspectionMasterPlan.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterId">
        /// The identifier of the Work Master
        /// </param>
        public Request(Guid workMasterId)
        {
            WorkMasterId = workMasterId;
        }

        /// <summary>
        /// The identifier of the Work Master
        /// </summary>
        public Guid WorkMasterId { get; }
    }

    /// <summary>
    /// One record returned by RFGetWorkMasterInspectionMasterPlan.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The identifier of the Inspection Master Plan.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural identifier of the Inspection Master Plan. Maximum length: 255
        /// </summary>
        public string? InspectionMasterPlanNId { get; init; }

        /// <summary>
        /// The revision of the Inspection Master Plan. Maximum length: 255
        /// </summary>
        public string? InspectionMasterPlanRev { get; init; }

        /// <summary>
        /// The identifier of the Work Master.
        /// </summary>
        public Guid? WorkMaster_Id { get; init; }

        /// <summary>
        /// A flag to identify if the association of Inspection Master Plan with Work Master is frozen. A True
        /// value indicates it is.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// The date of association of Inspection Master Plan with Work Master.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The date when the WorkMasterToInspectionMasterPlan entity was last updated.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }
    }
}
