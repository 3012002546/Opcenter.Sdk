namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents the Equipment Level in the engineering environment.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentLevel : Entity<EquipmentLevel>
{
    /// <summary>
    /// The natural key identifier of the Equipment Configuration Level. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Equipment Configuration Level.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Equipment Configuration Level.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The categorization value to be assigned to Equipment Configuration Level.
    /// </summary>
    public int? Level { get; set; }

    /// <summary>
    /// Flag indicating if the Equipment Configuration Level has been created by the system. If set to true,
    /// the Equipment Configuration Level cannot be deleted. Default: false
    /// </summary>
    public bool? IsSystemDefined { get; set; }
}
