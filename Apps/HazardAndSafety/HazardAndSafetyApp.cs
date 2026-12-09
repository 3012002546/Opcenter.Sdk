using HNS_MS = Opcenter.Sdk.Librarys.HNS_MS.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the HazardAndSafety App.
/// </summary>
public static class HazardAndSafetyApp
{
    /// <summary>
    /// Queries the ConfigurationEntityLink entity set.
    /// </summary>
    public static ODataEntitySet<HNS_MS.ConfigurationEntityLink> ConfigurationEntityLinks { get; } = new(OpcenterApps.HazardAndSafety, nameof(HNS_MS.ConfigurationEntityLink));

    /// <summary>
    /// Queries the HazardAndSafetyConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<HNS_MS.HazardAndSafetyConfiguration> HazardAndSafetyConfigurations { get; } = new(OpcenterApps.HazardAndSafety, nameof(HNS_MS.HazardAndSafetyConfiguration));

    /// <summary>
    /// Queries the HazardAndSafetyPictogram entity set.
    /// </summary>
    public static ODataEntitySet<HNS_MS.HazardAndSafetyPictogram> HazardAndSafetyPictograms { get; } = new(OpcenterApps.HazardAndSafety, nameof(HNS_MS.HazardAndSafetyPictogram));

    /// <summary>
    /// Queries the HazardAndSafetyPictogramsOfConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<HNS_MS.HazardAndSafetyPictogramsOfConfiguration> HazardAndSafetyPictogramsOfConfigurations { get; } = new(OpcenterApps.HazardAndSafety, nameof(HNS_MS.HazardAndSafetyPictogramsOfConfiguration));

    /// <summary>
    /// Queries the HazardAndSafetyStatement entity set.
    /// </summary>
    public static ODataEntitySet<HNS_MS.HazardAndSafetyStatement> HazardAndSafetyStatements { get; } = new(OpcenterApps.HazardAndSafety, nameof(HNS_MS.HazardAndSafetyStatement));

    /// <summary>
    /// Queries the HazardAndSafetyStatementsOfConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<HNS_MS.HazardAndSafetyStatementsOfConfiguration> HazardAndSafetyStatementsOfConfigurations { get; } = new(OpcenterApps.HazardAndSafety, nameof(HNS_MS.HazardAndSafetyStatementsOfConfiguration));
}
