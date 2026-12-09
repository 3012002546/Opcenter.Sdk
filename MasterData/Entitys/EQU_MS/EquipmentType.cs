namespace Opcenter.Sdk.MasterData.Entitys.EQU_MS;

/// <summary>
/// Represents a template for an Equipment Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentType : Entity<EquipmentType>
{
    /// <summary>
    /// The natural key identifier of the Equipment Type. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Equipment Type.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Equipment Type.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// true if you want the Equipment Type to be automatically used by the system when an Equipment
    /// Configuration is going to be created; false otherwise. Default: false
    /// </summary>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// The natural key identifier of the EquipmentLevel. Maximum length: 255
    /// </summary>
    public string? LevelNId { get; set; }

    /// <summary>
    /// The Opcenter StateMachines field.
    /// </summary>
    public List<EquipmentTypeStateMachine>? StateMachines { get; set; }

    /// <summary>
    /// The Opcenter EquipmentTypeProperties field.
    /// </summary>
    public List<EquipmentTypeProperty>? EquipmentTypeProperties { get; set; }
}
