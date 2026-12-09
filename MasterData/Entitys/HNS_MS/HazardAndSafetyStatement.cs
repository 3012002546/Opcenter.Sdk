namespace Opcenter.Sdk.MasterData.Entitys.HNS_MS;

/// <summary>
/// Defines a Hazard And Safety Statement.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public class HazardAndSafetyStatement : Entity<HazardAndSafetyStatement>
{
    /// <summary>
    /// The natural key identifier of the Hazard And Safety Statement. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Hazard And Safety Statement. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The additional information about the Hazard And Safety Statement. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter StatementsOfConfiguration field.
    /// </summary>
    public List<HazardAndSafetyStatementsOfConfiguration>? StatementsOfConfiguration { get; set; }
}
