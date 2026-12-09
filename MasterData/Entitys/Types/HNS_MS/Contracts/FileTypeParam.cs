namespace Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class FileTypeParam
{
    /// <summary>
    /// - Maximum length: 52428800
    /// </summary>
    public string contents { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 52428800
    /// </summary>
    public string data { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string name { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string type { get; set; } = string.Empty;
}
