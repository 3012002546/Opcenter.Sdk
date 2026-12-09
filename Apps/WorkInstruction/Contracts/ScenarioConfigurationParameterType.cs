namespace Opcenter.Sdk.Apps.WorkInstruction.Contracts;

/// <summary>
/// It defined the properties of Scenario configuration
/// </summary>
public class ScenarioConfigurationParameterType
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? ActionLabel { get; set; }
}
