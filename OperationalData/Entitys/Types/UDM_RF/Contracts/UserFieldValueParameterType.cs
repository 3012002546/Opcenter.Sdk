namespace Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the UserFieldValueParameterType value used by Opcenter.
/// </summary>
public class UserFieldValueParameterType
{
    /// <summary>
    /// The Opcenter UserFieldNId input field. Maximum length: 255.
    /// </summary>
    public string UserFieldNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter UserFieldValue input field. Maximum length: 512.
    /// </summary>
    public string? UserFieldValue { get; set; }
}
