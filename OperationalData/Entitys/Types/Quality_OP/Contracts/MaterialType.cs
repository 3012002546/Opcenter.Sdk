namespace Opcenter.Sdk.OperationalData.Entitys.Types.Quality_OP.Contracts;

/// <summary>
/// Represents the MaterialType value used by Opcenter.
/// </summary>
public class MaterialType
{
    /// <summary>
    /// The Opcenter MaterialNId input field. Maximum length: 255.
    /// </summary>
    public string MaterialNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MaterialName input field. Maximum length: 255.
    /// </summary>
    public string MaterialName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Revision input field. Maximum length: 255.
    /// </summary>
    public string Revision { get; set; } = string.Empty;
}
