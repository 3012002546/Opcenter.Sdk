namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to filter the Formulas the ReadAllFormulasForMasterRecipe command returns.
/// </summary>
public class GetAllFormulasForMasterRecipeArgs
{
    /// <summary>
    /// The Status of the Formula. Maximum length: 255
    /// </summary>
    public string? FormulaStateFilter { get; set; }

    /// <summary>
    /// The Name of the Formula Product. Maximum length: 255
    /// </summary>
    public string? ProductNameFilter { get; set; }

    /// <summary>
    /// The Name of the Master Recipe. Maximum length: 255
    /// </summary>
    public string MasterRecipeName { get; set; } = string.Empty;

    /// <summary>
    /// The Version of the Master Recipe. Maximum length: 255
    /// </summary>
    public string MasterRecipeVersion { get; set; } = string.Empty;
}
