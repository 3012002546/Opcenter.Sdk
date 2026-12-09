namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to retrieve all the Master Recipes, through the ReadMasterRecipeList command.
/// </summary>
public class MasterRecipeGet
{
    /// <summary>
    /// The handle of the Master Recipe. Maximum length: 255
    /// </summary>
    public string? RecipeHandle { get; set; }

    /// <summary>
    /// The name of the Msster Recipe. Maximum length: 255
    /// </summary>
    public string? RecipeName { get; set; }

    /// <summary>
    /// The version of the Msster Recipe. Maximum length: 255
    /// </summary>
    public string? RecipeVersion { get; set; }

    /// <summary>
    /// The name of the Master Recipe Product. Maximum length: 255
    /// </summary>
    public string? ProductName { get; set; }

    /// <summary>
    /// The Code of the Master Recipe Product. Maximum length: 255
    /// </summary>
    public string? ProductCode { get; set; }

    /// <summary>
    /// The Quantity of the Master Recipe Product.
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// The Current Status of the Master Recipe. Maximum length: 255
    /// </summary>
    public string? CurrentStatus { get; set; }

    /// <summary>
    /// The Current Extended Status of the Master Recipe. Maximum length: 255
    /// </summary>
    public string? CurrentStatusExtended { get; set; }
}
