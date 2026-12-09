namespace Opcenter.Sdk.MasterData.Entitys.HNS_MS;

/// <summary>
/// Defines a Hazard And Safety Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public class HazardAndSafetyConfiguration : Entity<HazardAndSafetyConfiguration>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Hazard And Safety Configuration. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Hazard And Safety Configuration. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter StatementsOfConfiguration field.
    /// </summary>
    public List<HazardAndSafetyStatementsOfConfiguration>? StatementsOfConfiguration { get; set; }

    /// <summary>
    /// The Opcenter PictogramsOfConfiguration field.
    /// </summary>
    public List<HazardAndSafetyPictogramsOfConfiguration>? PictogramsOfConfiguration { get; set; }
}
