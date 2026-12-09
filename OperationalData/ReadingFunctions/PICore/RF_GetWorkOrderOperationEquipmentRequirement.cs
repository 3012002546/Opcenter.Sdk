namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Retrieves the list of Work Order Operation Equipment Requirements, together with additional details.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderOperationEquipmentRequirement
    : ReadingFunctionBase<RF_GetWorkOrderOperationEquipmentRequirement, RF_GetWorkOrderOperationEquipmentRequirement.Request, RF_GetWorkOrderOperationEquipmentRequirement.Response>
{
    private RF_GetWorkOrderOperationEquipmentRequirement()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderOperationEquipmentRequirement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique identifier of the Work Order Operation Equipment Requirement.
        /// </summary>
        public Guid? WorkOrderOperationEquipmentRequirementId { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderOperationEquipmentRequirement.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The unique identifier of the Work Order Operation Equipment Requirement.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// TRUE if the Equipment Requirement is frozen; FALSE otherwise.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// The date in which the Equipment Requirement has been created.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The date in which the Equipment Requirement has been modified for the last time.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// TRUE is the Equipment Requirement is locked; FALSE otherwise.
        /// </summary>
        public bool? IsLocked { get; init; }

        /// <summary>
        /// TRUE if the Equipment Requirement has been marked to be cleaned; FALSE otherwise.
        /// </summary>
        public bool? ToBeCleaned { get; init; }

        /// <summary>
        /// The natural identifier of an Equipment Group. Maximum length: Max
        /// </summary>
        public string? EquipmentGroupNId { get; init; }

        /// <summary>
        /// The name associated with the Equipment Group. Maximum length: Max
        /// </summary>
        public string? EquipmentGroupName { get; init; }

        /// <summary>
        /// Additional information on the Material Group. Maximum length: Max
        /// </summary>
        public string? EquipmentGroupDescription { get; init; }

        /// <summary>
        /// The natural identifier of a piece of Equipment. Maximum length: Max
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The name associated with the piece of Equipment. Maximum length: Max
        /// </summary>
        public string? EquipmentName { get; init; }

        /// <summary>
        /// Additional information on the piece of Equipment. Maximum length: Max
        /// </summary>
        public string? EquipmentDescription { get; init; }

        /// <summary>
        /// The sequence number of the Equipment Requirement.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// A value which correlates Equipment Requirements. Maximum length: Max
        /// </summary>
        public string? RequirementTag { get; init; }

        /// <summary>
        /// The natural identifier of the Planned Equipment. Maximum length: Max
        /// </summary>
        public string? PlannedEquipmentNId { get; init; }

        /// <summary>
        /// The name associated with the Planned Equipment. Maximum length: Max
        /// </summary>
        public string? PlannedEquipmentName { get; init; }

        /// <summary>
        /// Additional information on the Planned Equipment. Maximum length: Max
        /// </summary>
        public string? PlannedEquipmentDescription { get; init; }

        /// <summary>
        /// The planned start time of the setup phase.
        /// </summary>
        public DateTimeOffset? PlannedSetupStartTime { get; init; }

        /// <summary>
        /// The planned end time of the setup phase.
        /// </summary>
        public DateTimeOffset? PlannedSetupEndTime { get; init; }

        /// <summary>
        /// TRUE if the Equipment Requirement is the most relevant in the list; FALSE otherwise.
        /// </summary>
        public bool? IsMain { get; init; }

        /// <summary>
        /// The unique identifier of the Work Order Operation the Equipment Requirement belongs to.
        /// </summary>
        public Guid? WorkOrderOperation_Id { get; init; }
    }
}
