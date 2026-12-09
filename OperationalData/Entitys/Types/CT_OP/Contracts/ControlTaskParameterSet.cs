namespace Opcenter.Sdk.OperationalData.Entitys.Types.CT_OP.Contracts;

/// <summary>
/// Represents the ControlTaskParameterSet value used by Opcenter.
/// </summary>
public class ControlTaskParameterSet
{
    /// <summary>
    /// The Opcenter TaskParameterNId input field. Maximum length: 255.
    /// </summary>
    public string TaskParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ControlTaskParameterName input field. Maximum length: 255.
    /// </summary>
    public string? ControlTaskParameterName { get; set; }

    /// <summary>
    /// The Opcenter MaterialName input field. Maximum length: 255.
    /// </summary>
    public string? MaterialName { get; set; }

    /// <summary>
    /// The Opcenter MaterialCode input field. Maximum length: 255.
    /// </summary>
    public string? MaterialCode { get; set; }

    /// <summary>
    /// The Opcenter ParameterValue input field. Maximum length: 512.
    /// </summary>
    public string? ParameterValue { get; set; }
}
