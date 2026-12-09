namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to retrieve the header Parameters of a specific Formula, through the
/// ReadFormulaHeaderParameters command.
/// </summary>
public class GetFormulaHeaderParametersArgs
{
    /// <summary>
    /// The Handle of the Formula. Maximum length: 255
    /// </summary>
    public string? FormulaHandle { get; set; }

    /// <summary>
    /// The Name of the Formula Category. Maximum length: 255
    /// </summary>
    public string? FormulaCategoryName { get; set; }

    /// <summary>
    /// The Name of the Formula. Maximum length: 255
    /// </summary>
    public string? FormulaName { get; set; }

    /// <summary>
    /// The Version of the Formula. Maximum length: 255
    /// </summary>
    public string? FormulaVersion { get; set; }
}
