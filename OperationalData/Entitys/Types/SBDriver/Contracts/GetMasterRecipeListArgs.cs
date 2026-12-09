namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the GetMasterRecipeListArgs value used by Opcenter.
/// </summary>
public class GetMasterRecipeListArgs
{
    /// <summary>
    /// The Opcenter ProductNameFilter input field. Maximum length: 255.
    /// </summary>
    public string? ProductNameFilter { get; set; }

    /// <summary>
    /// The Opcenter MasterRecipeNameFilter input field. Maximum length: 255.
    /// </summary>
    public string? MasterRecipeNameFilter { get; set; }

    /// <summary>
    /// The Opcenter MasterRecipeVersionFilter input field. Maximum length: 255.
    /// </summary>
    public string? MasterRecipeVersionFilter { get; set; }

    /// <summary>
    /// The Opcenter RecipeStateFilter input field. Maximum length: 255.
    /// </summary>
    public string? RecipeStateFilter { get; set; }
}
