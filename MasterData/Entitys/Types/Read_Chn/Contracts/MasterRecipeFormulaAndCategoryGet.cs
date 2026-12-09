namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to retrieve all the Master Recipes together with their Formulas and Formula
/// Categories, through the ReadAllMasterRecipeFormulaAndCategory command.
/// </summary>
public class MasterRecipeFormulaAndCategoryGet
{
    /// <summary>
    /// The name of the master recipe. Maximum length: 255
    /// </summary>
    public string MasterRecipeName { get; set; } = string.Empty;

    /// <summary>
    /// The version of the master recipe. Maximum length: 255
    /// </summary>
    public string MasterRecipeVersion { get; set; } = string.Empty;

    /// <summary>
    /// The name of the formula. Maximum length: 255
    /// </summary>
    public string? FormulaName { get; set; }

    /// <summary>
    /// The version of the formula. Maximum length: 255
    /// </summary>
    public string? FormulaVersion { get; set; }

    /// <summary>
    /// The name of the category eventually grouping formulas. Maximum length: 255
    /// </summary>
    public string? FormulaCategoryName { get; set; }

    /// <summary>
    /// The Quantity of the Master Recipe Product.
    /// </summary>
    public decimal? Quantity { get; set; }
}
