namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the MasterRecipeGet value used by Opcenter.
/// </summary>
public class MasterRecipeGet
{
    /// <summary>
    /// The Opcenter RecipeHandle input field. Maximum length: 255.
    /// </summary>
    public string? RecipeHandle { get; set; }

    /// <summary>
    /// The Opcenter RecipeName input field. Maximum length: 255.
    /// </summary>
    public string? RecipeName { get; set; }

    /// <summary>
    /// The Opcenter RecipeVersion input field. Maximum length: 255.
    /// </summary>
    public string? RecipeVersion { get; set; }

    /// <summary>
    /// The Opcenter ProductName input field. Maximum length: 255.
    /// </summary>
    public string? ProductName { get; set; }

    /// <summary>
    /// The Opcenter ProductCode input field. Maximum length: 255.
    /// </summary>
    public string? ProductCode { get; set; }

    /// <summary>
    /// The Opcenter Quantity input field.
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// The Opcenter CurrentStatus input field. Maximum length: 255.
    /// </summary>
    public string? CurrentStatus { get; set; }

    /// <summary>
    /// The Opcenter CurrentStatusExtended input field.
    /// </summary>
    public string? CurrentStatusExtended { get; set; }
}
