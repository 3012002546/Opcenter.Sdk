namespace Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Contracts;

/// <summary>
/// Defines the fields of the Signal Rule Configuration.
/// </summary>
public class SignalRuleConfigurationParameterType
{
    /// <summary>
    /// The type of Signal Rule Configuration. Possible values are Action, Filter, Source, Wiring Maximum
    /// length: 25
    /// </summary>
    public string ConfigurationType { get; set; } = string.Empty;

    /// <summary>
    /// The Signal Rule Configuration json structure. Maximum length: 2147483647
    /// </summary>
    public string? ConfigurationJson { get; set; }

    /// <summary>
    /// The Signal Rule Configuration json structure used to construct the UI. Maximum length: 2147483647
    /// </summary>
    public string? ConfigurationUIJson { get; set; }
}
