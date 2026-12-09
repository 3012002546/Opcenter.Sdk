namespace Opcenter.Sdk.MasterData.Entitys.Types.HazardAndSafety.Contracts;

/// <summary>
/// Parameter type describing a Hazard and Safety Statement
/// </summary>
public class StatementParameterType
{
    /// <summary>
    /// The natural identifier of the Statement Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Name of the Statement Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Description of the Statement Maximum length: 255
    /// </summary>
    public string? Description { get; set; }
}
