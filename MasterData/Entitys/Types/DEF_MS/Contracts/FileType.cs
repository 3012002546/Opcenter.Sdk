namespace Opcenter.Sdk.MasterData.Entitys.Types.DEF_MS.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class FileType
{
    /// <summary>
    /// The converted base64 string of the file Maximum length: 52428800
    /// </summary>
    public string contents { get; set; } = string.Empty;

    /// <summary>
    /// The type of the file (mimetype) Maximum length: 255
    /// </summary>
    public string type { get; set; } = string.Empty;

    /// <summary>
    /// The name of the file Maximum length: 255
    /// </summary>
    public string name { get; set; } = string.Empty;

    /// <summary>
    /// For internal use. The combination of type and contents. Maximum length: 52428800
    /// </summary>
    public string? data { get; set; }
}
