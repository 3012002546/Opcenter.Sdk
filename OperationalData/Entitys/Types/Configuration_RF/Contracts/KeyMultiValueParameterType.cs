namespace Opcenter.Sdk.OperationalData.Entitys.Types.Configuration_RF.Contracts;

/// <summary>
/// Represents the KeyMultiValueParameterType value used by Opcenter.
/// </summary>
public class KeyMultiValueParameterType
{
    /// <summary>
    /// The Opcenter Key input field. Maximum length: 255.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Val input field. Maximum length: 4000.
    /// </summary>
    public string Val { get; set; } = string.Empty;
}
