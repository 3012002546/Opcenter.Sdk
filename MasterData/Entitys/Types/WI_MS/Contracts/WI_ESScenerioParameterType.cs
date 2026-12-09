namespace Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Contracts;

/// <summary>
/// Represents a WI_ESScenario
/// </summary>
public class WI_ESScenerioParameterType
{
    /// <summary>
    /// The NId of the Work Instruction Step along with its Section NId in the format of
    /// &lt;Section_NId.Step_NId&gt;. Maximum length: 512
    /// </summary>
    public string WIElement_NId { get; set; } = string.Empty;

    /// <summary>
    /// The type of the Work Instruction Step. Maximum length: 255
    /// </summary>
    public string WIElement_Type { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Electronic Signature Scenario Configuration. Maximum length: 255
    /// </summary>
    public string ScenarioNId { get; set; } = string.Empty;
}
