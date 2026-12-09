namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class SegregationTagType
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string Id { get; set; } = string.Empty;
}
