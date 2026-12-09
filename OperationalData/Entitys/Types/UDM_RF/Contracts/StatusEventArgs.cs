namespace Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the StatusEventArgs value used by Opcenter.
/// </summary>
public class StatusEventArgs
{
    /// <summary>
    /// The Opcenter StateMachineNId input field. Maximum length: 255.
    /// </summary>
    public string StateMachineNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PreviousStatusNId input field. Maximum length: 255.
    /// </summary>
    public string PreviousStatusNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter CurrentStatusNId input field. Maximum length: 255.
    /// </summary>
    public string CurrentStatusNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter EntityId input field.
    /// </summary>
    public Guid EntityId { get; set; }

    /// <summary>
    /// The Opcenter EntityType input field. Maximum length: 255.
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter StatusOutcome input field.
    /// </summary>
    public StatusesOutcome StatusOutcome { get; set; }

    /// <summary>
    /// The Opcenter CurrentStatusColor input field. Maximum length: 255.
    /// </summary>
    public string? CurrentStatusColor { get; set; }

    /// <summary>
    /// The Opcenter CurrentStatusName input field. Maximum length: 255.
    /// </summary>
    public string? CurrentStatusName { get; set; }

    /// <summary>
    /// The Opcenter LastUpdatedOn input field.
    /// </summary>
    public DateTimeOffset? LastUpdatedOn { get; set; }

    /// <summary>
    /// The Opcenter CreatedOn input field.
    /// </summary>
    public DateTimeOffset? CreatedOn { get; set; }
}
