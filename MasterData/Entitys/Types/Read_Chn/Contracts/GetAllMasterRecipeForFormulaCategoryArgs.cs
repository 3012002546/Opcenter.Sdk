namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to filter the Mater Recipes the ReadAllFormulasForFormulaCategory command returns.
/// </summary>
public class GetAllMasterRecipeForFormulaCategoryArgs
{
    /// <summary>
    /// The Name of the Master Recipe Product. Maximum length: 255
    /// </summary>
    public string? ProductNameFilter { get; set; }

    /// <summary>
    /// The Name of the Master Recipe. Maximum length: 255
    /// </summary>
    public string? MasterRecipeNameFilter { get; set; }

    /// <summary>
    /// The Version of the Master Recipe. Maximum length: 255
    /// </summary>
    public string? MasterRecipeVersionFilter { get; set; }

    /// <summary>
    /// The Status of the Master Recipe. Maximum length: 255
    /// </summary>
    public string? RecipeStateFilter { get; set; }

    /// <summary>
    /// The Name of the Formula Category. Maximum length: 255
    /// </summary>
    public string CategoryName { get; set; } = string.Empty;
}
