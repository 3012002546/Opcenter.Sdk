namespace Opcenter.Sdk.Librarys.SBDriver.Contracts;

/// <summary>
/// Represents the GetAllFormulaArgs value used by Opcenter.
/// </summary>
public class GetAllFormulaArgs
{
    /// <summary>
    /// The Opcenter FormulaStateFilter input field. Maximum length: 255.
    /// </summary>
    public string? FormulaStateFilter { get; set; }
}
