namespace Opcenter.Sdk.MasterData.Entitys.Types.CHR_OPCUA_MS.Contracts;

/// <summary>
/// A list of details of Equipment and Automation Node Instance.
/// </summary>
public class EquipmentAutomationNodeInstanceType
{
    /// <summary>
    /// The natural identifier of the Equipment to be associated with Automation Node Instance. Maximum
    /// length: 255
    /// </summary>
    public string EquipmentNId { get; set; } = string.Empty;

    /// <summary>
    /// The natural identifier of the Automation Node Instance. Maximum length: 255
    /// </summary>
    public string AutomationNodeInstanceNId { get; set; } = string.Empty;

    /// <summary>
    /// The natural identifier of the Automation Node Parameter. Maximum length: 255
    /// </summary>
    public string AutomationParameterNId { get; set; } = string.Empty;
}
