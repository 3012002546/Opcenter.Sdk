using SGN_MS = Opcenter.Sdk.Librarys.SGN_MS.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Signals App.
/// </summary>
public static class SignalsApp
{
    /// <summary>
    /// Queries the HostSignalRuleRuntimeStatus entity set.
    /// </summary>
    public static ODataEntitySet<SGN_MS.HostSignalRuleRuntimeStatus> HostSignalRuleRuntimeStatuses { get; } = new(OpcenterApps.Signals, nameof(SGN_MS.HostSignalRuleRuntimeStatus));

    /// <summary>
    /// Queries the SignalRuleConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<SGN_MS.SignalRuleConfiguration> SignalRuleConfigurations { get; } = new(OpcenterApps.Signals, nameof(SGN_MS.SignalRuleConfiguration));

    /// <summary>
    /// Queries the SignalRule entity set.
    /// </summary>
    public static ODataEntitySet<SGN_MS.SignalRule> SignalRules { get; } = new(OpcenterApps.Signals, nameof(SGN_MS.SignalRule));
}
