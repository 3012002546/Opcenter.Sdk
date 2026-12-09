using Configuration_RF = Opcenter.Sdk.Librarys.Configuration_RF.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Configuration App.
/// </summary>
public static class ConfigurationApp
{
    /// <summary>
    /// Queries the ConfigurationAppDomain entity set.
    /// </summary>
    public static ODataEntitySet<Configuration_RF.ConfigurationAppDomain> ConfigurationAppDomains { get; } = new(OpcenterApps.Configuration, nameof(Configuration_RF.ConfigurationAppDomain));

    /// <summary>
    /// Queries the ConfigurationKeyMultiValue entity set.
    /// </summary>
    public static ODataEntitySet<Configuration_RF.ConfigurationKeyMultiValue> ConfigurationKeyMultiValues { get; } = new(OpcenterApps.Configuration, nameof(Configuration_RF.ConfigurationKeyMultiValue));

    /// <summary>
    /// Queries the ConfigurationKey entity set.
    /// </summary>
    public static ODataEntitySet<Configuration_RF.ConfigurationKey> ConfigurationKeys { get; } = new(OpcenterApps.Configuration, nameof(Configuration_RF.ConfigurationKey));
}
