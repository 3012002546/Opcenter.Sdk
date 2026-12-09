namespace Opcenter.Sdk.MasterData.Entitys.SGN_MS;

/// <summary>
/// Defines a Signal Rule Template.
/// </summary>
public class SignalRuleTemplate : Entity
{
    /// <summary>
    /// The name assigned to the Signal Rule Template.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Signal Rule Template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Signal Rule Template. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Indicates if the Template is set as default. The Default template is used whenever a template is not
    /// specified. Default: false
    /// </summary>
    public bool? IsDefault { get; set; }
}
