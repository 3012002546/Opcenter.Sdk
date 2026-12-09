namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to filter the Formulas the ReadAllFormulas command returns.
/// </summary>
public class GetAllFormulaArgs
{
    /// <summary>
    /// The Status of the Formula. Maximum length: 255
    /// </summary>
    public string? FormulaStateFilter { get; set; }
}
