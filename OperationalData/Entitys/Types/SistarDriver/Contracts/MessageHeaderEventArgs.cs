namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the MessageHeaderEventArgs value used by Opcenter.
/// </summary>
public class MessageHeaderEventArgs
{
    /// <summary>
    /// The Opcenter MessageId input field.
    /// </summary>
    public string MessageId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MessageType input field.
    /// </summary>
    public string MessageType { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MessageAction input field.
    /// </summary>
    public string MessageAction { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MessageTimestamp input field.
    /// </summary>
    public DateTimeOffset MessageTimestamp { get; set; }

    /// <summary>
    /// The Opcenter MessageSource input field.
    /// </summary>
    public string MessageSource { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MessageDestination input field.
    /// </summary>
    public string MessageDestination { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter MessageRequestId input field.
    /// </summary>
    public string? MessageRequestId { get; set; }

    /// <summary>
    /// The Opcenter MessageAutomationIdentifier input field.
    /// </summary>
    public string MessageAutomationIdentifier { get; set; } = string.Empty;
}
