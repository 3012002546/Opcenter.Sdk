namespace Opcenter.Sdk.MasterData.Entitys.EQU_MS;

/// <summary>
/// Represents the Equipment in the engineering environment.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentConfiguration : Entity<EquipmentConfiguration>
{
    /// <summary>
    /// The natural key identifier of the Equipment Configuration. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Equipment Configuration.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Equipment Configuration.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the related Equipment Type. Maximum length: 255
    /// </summary>
    public string? EquipmentTypeNId { get; set; }

    /// <summary>
    /// The natural key identifier of the EquipmentLevel. Maximum length: 255
    /// </summary>
    public string? LevelNId { get; set; }

    /// <summary>
    /// The Opcenter StateMachines field.
    /// </summary>
    public List<EquipmentConfigurationStateMachine>? StateMachines { get; set; }

    /// <summary>
    /// The Opcenter EquipmentGroupConfigurations field.
    /// </summary>
    public List<EquipmentGroupConfiguration>? EquipmentGroupConfigurations { get; set; }

    /// <summary>
    /// The Opcenter EquipmentConfigurationProperties field.
    /// </summary>
    public List<EquipmentConfigurationProperty>? EquipmentConfigurationProperties { get; set; }
}
