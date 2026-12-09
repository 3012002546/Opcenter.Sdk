using ES_MS = Opcenter.Sdk.Librarys.ES_MS.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the AuditTrail App.
/// </summary>
public static class AuditTrailApp
{
    /// <summary>
    /// Queries the ScenarioConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<ES_MS.ScenarioConfiguration> ScenarioConfigurations { get; } = new(OpcenterApps.AuditTrail, nameof(ES_MS.ScenarioConfiguration));

    /// <summary>
    /// Queries the SignatureConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<ES_MS.SignatureConfiguration> SignatureConfigurations { get; } = new(OpcenterApps.AuditTrail, nameof(ES_MS.SignatureConfiguration));
}
