namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type for retrieving data about Formula Categories.
/// </summary>
public class FormulaCategory
{
    /// <summary>
    /// The Name of the Formula Category. Maximum length: 255
    /// </summary>
    public string? CategoryName { get; set; }

    /// <summary>
    /// The Handle of the Formula Category. Maximum length: 255
    /// </summary>
    public string? CategoryHandle { get; set; }
}
