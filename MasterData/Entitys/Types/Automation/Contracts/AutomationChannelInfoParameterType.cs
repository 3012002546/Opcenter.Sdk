namespace Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts;

/// <summary>
/// Information about the selected Automation Channel
/// </summary>
public class AutomationChannelInfoParameterType
{
    /// <summary>
    /// -
    /// </summary>
    public int? ReconnectTime { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// -
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.SecurityPolicy? SecurityPolicy { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.MessageSecurityMode? MessageSecurityMode { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Password { get; set; }
}
