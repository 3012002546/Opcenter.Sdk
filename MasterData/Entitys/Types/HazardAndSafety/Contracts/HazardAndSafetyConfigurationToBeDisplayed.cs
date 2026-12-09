namespace Opcenter.Sdk.MasterData.Entitys.Types.HazardAndSafety.Contracts;

/// <summary>
/// All the properties of a HazardAndSafetyConfiguration that will be displayed in the Material App.
/// </summary>
public class HazardAndSafetyConfigurationToBeDisplayed
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string ConfigurationNId { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string ConfigurationRevision { get; set; } = string.Empty;

    /// <summary>
    /// -
    /// </summary>
    public Guid ConfigurationLinkId { get; set; }
}
