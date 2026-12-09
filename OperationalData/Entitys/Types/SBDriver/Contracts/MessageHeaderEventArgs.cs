namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the MessageHeaderEventArgs value used by Opcenter.
/// </summary>
public class MessageHeaderEventArgs
{
    /// <summary>
    /// The Opcenter MessageId input field. Maximum length: 255.
    /// </summary>
    public string? MessageId { get; set; }

    /// <summary>
    /// The Opcenter MessageType input field. Maximum length: 255.
    /// </summary>
    public string? MessageType { get; set; }

    /// <summary>
    /// The Opcenter MessageAction input field. Maximum length: 255.
    /// </summary>
    public string? MessageAction { get; set; }

    /// <summary>
    /// The Opcenter MessageTimestamp input field.
    /// </summary>
    public DateTimeOffset? MessageTimestamp { get; set; }

    /// <summary>
    /// The Opcenter MessageSource input field. Maximum length: 255.
    /// </summary>
    public string? MessageSource { get; set; }

    /// <summary>
    /// The Opcenter MessageDestination input field. Maximum length: 255.
    /// </summary>
    public string? MessageDestination { get; set; }

    /// <summary>
    /// The Opcenter MessageRequestId input field. Maximum length: 255.
    /// </summary>
    public string? MessageRequestId { get; set; }

    /// <summary>
    /// The Opcenter MessagePCellName input field. Maximum length: 255.
    /// </summary>
    public string? MessagePCellName { get; set; }
}
