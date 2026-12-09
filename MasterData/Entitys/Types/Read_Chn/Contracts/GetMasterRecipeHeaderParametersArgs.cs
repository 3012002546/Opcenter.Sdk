namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to retrieve the header Parameters of a specific Master Recipe, through the
/// ReadMasterRecipeHeaderParameters command.
/// </summary>
public class GetMasterRecipeHeaderParametersArgs
{
    /// <summary>
    /// The Name of the Master Recipe, whose header parameters you want to retrieve. Maximum length: 255
    /// </summary>
    public string MasterRecipeName { get; set; } = string.Empty;

    /// <summary>
    /// The Version of the Master Recipe, whose header parameters you want to retrieve. Maximum length: 255
    /// </summary>
    public string MasterRecipeVersion { get; set; } = string.Empty;
}
