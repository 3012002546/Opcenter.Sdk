namespace Opcenter.Sdk.MasterData.Entitys.EQU_MS.Apps.DefectEquipment;

/// <summary>
/// Represents the Equipment in the engineering environment.
/// </summary>
[OpcenterApp(OpcenterApps.DefectEquipment)]
public class DefectEquipment_EquipmentConfiguration : Entity<DefectEquipment_EquipmentConfiguration>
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
}
