namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the GetMasterRecipeHeaderParametersArgs value used by Opcenter.
/// </summary>
public class GetMasterRecipeHeaderParametersArgs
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
