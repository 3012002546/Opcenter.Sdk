namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the GetAllFormulasForMasterRecipeArgs value used by Opcenter.
/// </summary>
public class GetAllFormulasForMasterRecipeArgs
{
    /// <summary>
    /// The Opcenter MasterRecipeName input field. Maximum length: 255.
    /// </summary>
    public string MasterRecipeName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MasterRecipeVersion input field. Maximum length: 255.
    /// </summary>
    public string MasterRecipeVersion { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter FormulaStateFilter input field. Maximum length: 255.
    /// </summary>
    public string? FormulaStateFilter { get; set; }

    /// <summary>
    /// The Opcenter ProductNameFilter input field. Maximum length: 255.
    /// </summary>
    public string? ProductNameFilter { get; set; }
}
