using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// Represents the Equipment or group of Equipment where the Work Order Operation will be executed. If you
/// specify both the Equipment Group and the Equipment, the Equipment must belong to the specified Equipment
/// Group.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkOrderOperationEquipmentRequirement : Entity<WorkOrderOperationEquipmentRequirement>
{
    /// <summary>
    /// The natural identifier of the Group of Equipment where the Work Order Operation can be executed.
    /// Maximum length: 255
    /// </summary>
    public string? EquipmentGroupNId { get; set; }

    /// <summary>
    /// The natural identifier of the piece of equipment where the Work Order Operation can be executed.
    /// Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// Specifies the priority of the piece of equipment or the Equipment Group used when assigning it to the
    /// Work Order Operation.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The Work Order Operation the Equipment Requirement is assigned to.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_OP.Entities.WorkOrderOperation? WorkOrderOperation { get; set; }

    /// <summary>
    /// This field is used to indicate Requirements related to each other. Maximum length: Max
    /// </summary>
    public string? RequirementTag { get; set; }

    /// <summary>
    /// The natural identifier of the piece of equipment planned by the APS. Maximum length: 255
    /// </summary>
    public string? PlannedEquipmentNId { get; set; }

    /// <summary>
    /// The planned start time of the setup phase.
    /// </summary>
    public DateTimeOffset? PlannedSetupStartTime { get; set; }

    /// <summary>
    /// The planned end time of the setup phase.
    /// </summary>
    public DateTimeOffset? PlannedSetupEndTime { get; set; }

    /// <summary>
    /// TRUE if the Equipment Requirement is the most relevant in the list; FALSE otherwise. This property
    /// applies to Equipment Group only. Only one Equipment Requirement can be set as Main. Default: false
    /// </summary>
    public bool? IsMain { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperation.
    /// </summary>
    public Guid? WorkOrderOperation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkOrderOperation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrderOperation_IsDeleted { get; set; }
}
