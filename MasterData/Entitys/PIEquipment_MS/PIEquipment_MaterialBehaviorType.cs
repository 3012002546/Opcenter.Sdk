namespace Opcenter.Sdk.MasterData.Entitys.PIEquipment_MS;

/// <summary>
/// Represents the Material Behavior used by an Equipment for Material handling. Available types are:
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public class PIEquipment_MaterialBehaviorType : Entity<PIEquipment_MaterialBehaviorType>
{
    /// <summary>
    /// The natural key identifier of the Material Behavior Type to be applied to the Equipment. Maximum
    /// length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Material Behavior Type. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Material Behavior Type. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }
}
