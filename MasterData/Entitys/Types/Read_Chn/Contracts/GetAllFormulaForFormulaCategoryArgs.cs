namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to filter the Formulas the ReadAllFormulasForFormulaCategory command returns.
/// </summary>
public class GetAllFormulaForFormulaCategoryArgs
{
    /// <summary>
    /// The Status of the Formula. Maximum length: 255
    /// </summary>
    public string? FormulaStateFilter { get; set; }

    /// <summary>
    /// The Name of the Formula Category. Maximum length: 255
    /// </summary>
    public string CategoryName { get; set; } = string.Empty;
}
