namespace Opcenter.Sdk.OperationalData.Entitys.Types.BRC_OP.Contracts;

/// <summary>
/// Represents the BarcodeValidationStructureParameterType value used by Opcenter.
/// </summary>
public class BarcodeValidationStructureParameterType
{
    /// <summary>
    /// The Opcenter ItemTypeNId input field. Maximum length: 255.
    /// </summary>
    public string ItemTypeNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ItemTypeValue input field. Maximum length: 255.
    /// </summary>
    public string ItemTypeValue { get; set; } = string.Empty;
}
