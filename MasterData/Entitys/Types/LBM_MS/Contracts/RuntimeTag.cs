namespace Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts;

/// <summary>
/// Parameter Type for runtime tags containing Name and Value properties.
/// </summary>
public class RuntimeTag
{
    /// <summary>
    /// The natural key identifier of the Label Tag. Maximum length: 255
    /// </summary>
    public string TagName { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Label Tag. Maximum length: 255
    /// </summary>
    public string TagValue { get; set; } = string.Empty;
}
