namespace Opcenter.Sdk.Librarys.SBDriver.Contracts;

/// <summary>
/// Represents the GetMasterRecipeStructureArgs value used by Opcenter.
/// </summary>
public class GetMasterRecipeStructureArgs
{
    /// <summary>
    /// The Opcenter MasterRecipeName input field. Maximum length: 255.
    /// </summary>
    public string MasterRecipeName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MasterRecipeVersion input field. Maximum length: 255.
    /// </summary>
    public string MasterRecipeVersion { get; set; } = string.Empty;
}
