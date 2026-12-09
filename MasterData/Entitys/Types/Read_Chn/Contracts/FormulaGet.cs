namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type for retrieving all the Formulas.
/// </summary>
public class FormulaGet
{
    /// <summary>
    /// The Handle of the Formula Category. Maximum length: 255
    /// </summary>
    public string? FormulaCategoryHandle { get; set; }

    /// <summary>
    /// The Name of the Formula Category. Maximum length: 255
    /// </summary>
    public string? FormulaCategoryName { get; set; }

    /// <summary>
    /// The Handle of the Formula. Maximum length: 255
    /// </summary>
    public string? FormulaHandle { get; set; }

    /// <summary>
    /// The Name of the Formula. Maximum length: 255
    /// </summary>
    public string? FormulaName { get; set; }

    /// <summary>
    /// The Version of the Formula. Maximum length: 255
    /// </summary>
    public string? FormulaVersion { get; set; }

    /// <summary>
    /// The Name of the Formula Product. Maximum length: 255
    /// </summary>
    public string? ProductName { get; set; }

    /// <summary>
    /// The Code of the Formula Product. Maximum length: 255
    /// </summary>
    public string? ProductCode { get; set; }

    /// <summary>
    /// The Quantity of the Formula Product.
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// The Current Status of the Formula. Maximum length: 255
    /// </summary>
    public string? CurrentFormulaStatus { get; set; }

    /// <summary>
    /// The Current Extended Status of the Formula. Maximum length: 255
    /// </summary>
    public string? CurrentFormulaStatusExtended { get; set; }
}
