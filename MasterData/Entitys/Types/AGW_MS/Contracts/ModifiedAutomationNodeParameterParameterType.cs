namespace Opcenter.Sdk.MasterData.Entitys.Types.AGW_MS.Contracts;

/// <summary>
/// Represents the ModifiedAutomationNodeParameterParameterType value used by Opcenter.
/// </summary>
public class ModifiedAutomationNodeParameterParameterType
{
    /// <summary>
    /// The Opcenter AutomationNodeParameterName input field. Maximum length: 255.
    /// </summary>
    public string AutomationNodeParameterName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter AutomationNodeParameterValue input field.
    /// </summary>
    public string AutomationNodeParameterValue { get; set; } = string.Empty;
}
