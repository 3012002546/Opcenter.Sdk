using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// Represents the piece of equipment used by a Work Order Operation and linked to one of its Equipment
/// Requirements.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkOrderOperationActualEquipment : Entity<WorkOrderOperationActualEquipment>
{
    /// <summary>
    /// The natural key identifier of the piece of equipment which was actually used. Maximum length: 255
    /// </summary>
    public string? ActualEquipmentNId { get; set; }

    /// <summary>
    /// The Work Order Operation to which the Actual Equipment is associated.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_OP.Entities.WorkOrderOperation? WorkOrderOperation { get; set; }

    /// <summary>
    /// The natural identifier of the piece of equipment where the Work Order Operation can be executed.
    /// Maximum length: 255
    /// </summary>
    public string? RequiredEquipmentNId { get; set; }

    /// <summary>
    /// The natural identifier of the Group of Equipment where the Work Order Operation can be executed.
    /// Maximum length: 255
    /// </summary>
    public string? RequiredEquipmentGroupNId { get; set; }

    /// <summary>
    /// Specifies the priority of the piece of equipment or the Equipment Group used when assigning it to the
    /// Work Order Operation.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// This field is used to indicate Requirements related to each other. Maximum length: 255
    /// </summary>
    public string? RequirementTag { get; set; }

    /// <summary>
    /// The natural identifier of the piece of equipment planned by the APS. Maximum length: 255
    /// </summary>
    public string? PlannedEquipmentNId { get; set; }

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
