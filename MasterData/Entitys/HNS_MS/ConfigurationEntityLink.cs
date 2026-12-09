namespace Opcenter.Sdk.MasterData.Entitys.HNS_MS;

/// <summary>
/// Entity used to link the HazardAndSafetyConfiguration Entity with other Entities.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public class ConfigurationEntityLink : Entity<ConfigurationEntityLink>
{
    /// <summary>
    /// The natural key identifier of the HazardAndSafetyConfiguration. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string ConfigurationNId { get; set; } = string.Empty;

    /// <summary>
    /// The type of the Linked Entity. Maximum length: 255
    /// </summary>
    public string? LinkedEntityType { get; set; }

    /// <summary>
    /// The revision of the HazardAndSafetyConfiguration. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string ConfigurationRevision { get; set; } = string.Empty;

    /// <summary>
    /// The Id of the Linked Entity. Part of the logical key in the Opcenter model.
    /// </summary>
    public Guid LinkedEntityId { get; set; }
}
