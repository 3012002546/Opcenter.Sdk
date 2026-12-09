using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the UserFieldParameterType value used by Opcenter.
/// </summary>
public class UserFieldParameterType
{
    /// <summary>
    /// The Opcenter UserFieldValue input field. Maximum length: 512.
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// The Opcenter UserFieldType input field.
    /// </summary>
    public SupportedTypes UserFieldType { get; set; }

    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string NId { get; set; } = string.Empty;
}
