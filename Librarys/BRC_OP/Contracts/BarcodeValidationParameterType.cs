namespace Opcenter.Sdk.Librarys.BRC_OP.Contracts;

/// <summary>
/// Represents the BarcodeValidationParameterType value used by Opcenter.
/// </summary>
public class BarcodeValidationParameterType
{
    /// <summary>
    /// The Opcenter RuleNId input field. Maximum length: 255.
    /// </summary>
    public string RuleNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter BarcodeValidationResultList input field.
    /// </summary>
    public List<BarcodeValidationStructureParameterType>? BarcodeValidationResultList { get; set; }
}
