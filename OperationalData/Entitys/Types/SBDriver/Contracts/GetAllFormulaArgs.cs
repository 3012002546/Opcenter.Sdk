namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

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
