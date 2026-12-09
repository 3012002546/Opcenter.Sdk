namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the GetAllFormulaForFormulaCategoryArgs value used by Opcenter.
/// </summary>
public class GetAllFormulaForFormulaCategoryArgs
{
    /// <summary>
    /// The Opcenter CategoryName input field. Maximum length: 255.
    /// </summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter FormulaStateFilter input field. Maximum length: 255.
    /// </summary>
    public string? FormulaStateFilter { get; set; }
}
