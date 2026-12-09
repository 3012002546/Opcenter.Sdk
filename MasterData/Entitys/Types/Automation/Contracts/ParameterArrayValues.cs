namespace Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts;

/// <summary>
/// Represents the values and the natural key identifier of a specific Automation Node Type Parameter or
/// Automation Node Instance Parameter.
/// </summary>
public class ParameterArrayValues
{
    /// <summary>
    /// The value list of the Automation Node Type Parameter.
    /// </summary>
    public List<string> Values { get; set; } = null!;

    /// <summary>
    /// The natural key identifier of the selected Automation Node Type Parameter or Automation Node Instance
    /// Parameter. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;
}
