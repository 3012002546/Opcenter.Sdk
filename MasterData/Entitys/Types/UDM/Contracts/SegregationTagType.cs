namespace Opcenter.Sdk.MasterData.Entitys.Types.UDM.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class SegregationTagType
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Color { get; set; }
}
