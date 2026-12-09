namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the GetFormulaHeaderParametersArgs value used by Opcenter.
/// </summary>
public class GetFormulaHeaderParametersArgs
{
    /// <summary>
    /// The Opcenter FormulaHandle input field. Maximum length: 255.
    /// </summary>
    public string? FormulaHandle { get; set; }

    /// <summary>
    /// The Opcenter FormulaCategoryName input field. Maximum length: 255.
    /// </summary>
    public string? FormulaCategoryName { get; set; }

    /// <summary>
    /// The Opcenter FormulaName input field. Maximum length: 255.
    /// </summary>
    public string? FormulaName { get; set; }

    /// <summary>
    /// The Opcenter FormulaVersion input field. Maximum length: 255.
    /// </summary>
    public string? FormulaVersion { get; set; }
}
