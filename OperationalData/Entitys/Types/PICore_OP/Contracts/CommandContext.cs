namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

/// <summary>
/// Represents the CommandContext value used by Opcenter.
/// </summary>
public class CommandContext
{
    /// <summary>
    /// The Opcenter OrderNId input field. Maximum length: 255.
    /// </summary>
    public string? OrderNId { get; set; }

    /// <summary>
    /// The Opcenter WorkMasterNId input field. Maximum length: 255.
    /// </summary>
    public string? WorkMasterNId { get; set; }

    /// <summary>
    /// The Opcenter WorkMasterRevision input field. Maximum length: 128.
    /// </summary>
    public string? WorkMasterRevision { get; set; }

    /// <summary>
    /// The Opcenter MaterialNId input field. Maximum length: 255.
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The Opcenter MaterialRevision input field. Maximum length: 128.
    /// </summary>
    public string? MaterialRevision { get; set; }
}
