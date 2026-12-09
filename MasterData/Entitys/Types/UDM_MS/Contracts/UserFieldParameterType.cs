using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts;

/// <summary>
/// Defines the base User Field parameter type as key, value and type.
/// </summary>
public class UserFieldParameterType
{
    /// <summary>
    /// The value of the User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// The natural key identifier of the User Field. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The type of the User Field.
    /// </summary>
    public SupportedTypes UserFieldType { get; set; }
}
