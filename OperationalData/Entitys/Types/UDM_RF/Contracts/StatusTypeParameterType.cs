namespace Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the StatusTypeParameterType value used by Opcenter.
/// </summary>
public class StatusTypeParameterType
{
    /// <summary>
    /// The Opcenter StateMachineNId input field. Maximum length: 255.
    /// </summary>
    public string StateMachineNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter StatusNId input field. Maximum length: 255.
    /// </summary>
    public string StatusNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Outcome input field.
    /// </summary>
    public StatusesOutcome Outcome { get; set; }

    /// <summary>
    /// The Opcenter Color input field. Maximum length: 255.
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// The Opcenter Name input field. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }
}
