namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// The filtering properties for the GetAllMasterRecipeForFormula command.
/// </summary>
public class GetAllMasterRecipeForFormulaArgs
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
    /// the Status of the Master Recipe. Maximum length: 255
    /// </summary>
    public string? RecipeStateFilter { get; set; }

    /// <summary>
    /// The Name of the Formula. Maximum length: 255
    /// </summary>
    public string FormulaName { get; set; } = string.Empty;

    /// <summary>
    /// The Version of the Formula. Maximum length: 255
    /// </summary>
    public string FormulaVersion { get; set; } = string.Empty;
}
