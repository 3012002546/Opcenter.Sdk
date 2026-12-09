namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the FormulaGet value used by Opcenter.
/// </summary>
public class FormulaGet
{
    /// <summary>
    /// The Opcenter FormulaCategoryHandle input field. Maximum length: 255.
    /// </summary>
    public string? FormulaCategoryHandle { get; set; }

    /// <summary>
    /// The Opcenter FormulaCategoryName input field. Maximum length: 255.
    /// </summary>
    public string? FormulaCategoryName { get; set; }

    /// <summary>
    /// The Opcenter FormulaHandle input field. Maximum length: 255.
    /// </summary>
    public string? FormulaHandle { get; set; }

    /// <summary>
    /// The Opcenter FormulaName input field. Maximum length: 255.
    /// </summary>
    public string? FormulaName { get; set; }

    /// <summary>
    /// The Opcenter FormulaVersion input field. Maximum length: 255.
    /// </summary>
    public string? FormulaVersion { get; set; }

    /// <summary>
    /// The Opcenter ProductName input field. Maximum length: 255.
    /// </summary>
    public string? ProductName { get; set; }

    /// <summary>
    /// The Opcenter ProductCode input field. Maximum length: 255.
    /// </summary>
    public string? ProductCode { get; set; }

    /// <summary>
    /// The Opcenter Quantity input field.
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// The Opcenter CurrentFormulaStatus input field. Maximum length: 255.
    /// </summary>
    public string? CurrentFormulaStatus { get; set; }

    /// <summary>
    /// The Opcenter CurrentFormulaStatusExtended input field.
    /// </summary>
    public string? CurrentFormulaStatusExtended { get; set; }
}
