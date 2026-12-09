namespace Opcenter.Sdk.OperationalData.Entitys.PITnT_OP.Apps.PIEquipment;

/// <summary>
/// Represents a set of information on a changing status of Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public class PIEquipment_EquipmentOperationTracking : Entity<PIEquipment_EquipmentOperationTracking>
{
    /// <summary>
    /// The natural key identifier of the tracked Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The name assigned to the tracked Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentName { get; set; }

    /// <summary>
    /// The natural key identifier of the tracked Equipment State Machine. Maximum length: 255
    /// </summary>
    public string? EquipmentStateMachineNId { get; set; }

    /// <summary>
    /// The natural key identifier of the tracked Equipment Status. Maximum length: 255
    /// </summary>
    public string? EquipmentStatusNId { get; set; }

    /// <summary>
    /// The actor which has executed the operation. Maximum length: 255
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// The natural key identifier of the associated Entity. Maximum length: 255
    /// </summary>
    public string? AllocatedEntityNId { get; set; }

    /// <summary>
    /// The revision of the associated Entity. Maximum length: 255
    /// </summary>
    public string? AllocatedEntityRevision { get; set; }

    /// <summary>
    /// The Type of the associated Entity. Maximum length: 255
    /// </summary>
    public string? AllocatedEntityType { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Order that uses the tracked Equipment. Maximum length: 255
    /// </summary>
    public string? WorkOrderNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Order Operation that uses the tracked Equipment. Maximum
    /// length: 255
    /// </summary>
    public string? WorkOrderOperationNId { get; set; }

    /// <summary>
    /// The full name of the actor which has executed the operation. Maximum length: 512
    /// </summary>
    public string? UserFullName { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid? ProductionHistoryRecordId { get; set; }

    /// <summary>
    /// The primary identifier of the tracked Equipment.
    /// </summary>
    public Guid EquipmentId { get; set; }

    /// <summary>
    /// Time (in UTC) when the operation was executed.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// The Opcenter Properties field.
    /// </summary>
    public List<PIEquipment_EquipmentOperationTrackingProperty>? Properties { get; set; }
}
