namespace Opcenter.Sdk.OperationalData.Entitys.Types.IN_MSG_OP.Contracts;

/// <summary>
/// Represents the DictionaryParameterTypeCreate value used by Opcenter.
/// </summary>
public class DictionaryParameterTypeCreate
{
    /// <summary>
    /// The Opcenter DictionaryNId input field. Maximum length: 255.
    /// </summary>
    public string DictionaryNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter DictionaryValue input field. Maximum length: 255.
    /// </summary>
    public string? DictionaryValue { get; set; }
}
