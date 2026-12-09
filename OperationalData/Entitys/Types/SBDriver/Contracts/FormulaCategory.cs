namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the FormulaCategory value used by Opcenter.
/// </summary>
public class FormulaCategory
{
    /// <summary>
    /// The Opcenter CategoryName input field. Maximum length: 255.
    /// </summary>
    public string? CategoryName { get; set; }

    /// <summary>
    /// The Opcenter CategoryHandle input field. Maximum length: 255.
    /// </summary>
    public string? CategoryHandle { get; set; }
}
