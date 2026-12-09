namespace Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the ParameterValueParameterType value used by Opcenter.
/// </summary>
public class ParameterValueParameterType
{
    /// <summary>
    /// The Opcenter ParameterNId input field. Maximum length: 255.
    /// </summary>
    public string ParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ParameterValue input field. Maximum length: 512.
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The Opcenter ParameterUoMNId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterUoMNId { get; set; }
}
