namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to filter the Master Recipes returned by the ReadMasterRecipeList command.
/// </summary>
public class GetMasterRecipeListArgs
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
}
