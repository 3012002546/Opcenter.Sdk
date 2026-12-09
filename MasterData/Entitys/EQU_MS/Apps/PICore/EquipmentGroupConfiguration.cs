namespace Opcenter.Sdk.MasterData.Entitys.EQU_MS.Apps.PICore;

/// <summary>
/// Represents a collection of Equipment in the engineering environment.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class EquipmentGroupConfiguration : Entity<EquipmentGroupConfiguration>
{
    /// <summary>
    /// The natural key identifier of the Equipment Group Configuration. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Equipment Group Configuration.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Equipment Group Configuration.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The list of Equipment Configurations that belong to the Equipment Group Configuration you are
    /// defining.
    /// </summary>
    public List<EquipmentConfiguration>? EquipmentConfigurations { get; set; }

    /// <summary>
    /// A label that further classifies the Equipment Group Configuration either from a logical or a
    /// functional point of view. This parameter can be used to create implicit relationships among different
    /// Equipment Groups. Maximum length: 255
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<EquipmentGroupConfiguration>? EquipmentGroupConfigurationParents { get; set; }

    /// <summary>
    /// The Opcenter EquipmentGroupConfigurationChildren field.
    /// </summary>
    public List<EquipmentGroupConfiguration>? EquipmentGroupConfigurationChildren { get; set; }
}
