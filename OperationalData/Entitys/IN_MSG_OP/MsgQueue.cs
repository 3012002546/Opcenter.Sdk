namespace Opcenter.Sdk.OperationalData.Entitys.IN_MSG_OP;

/// <summary>
/// This entity will be used to store automation messages.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public class MsgQueue : Entity<MsgQueue>
{
    /// <summary>
    /// Timestamp of the message.
    /// </summary>
    public DateTimeOffset? TimeStamp { get; set; }

    /// <summary>
    /// The natural key identifier of automation node type. Maximum length: 255
    /// </summary>
    public string? MessageType { get; set; }

    /// <summary>
    /// The natural key identifier of automation node instance. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string SourceInstance { get; set; } = string.Empty;

    /// <summary>
    /// Type of system in communication. Maximum length: 255
    /// </summary>
    public string? ExternalSystem { get; set; }

    /// <summary>
    /// Identifier of the message exchanged with the automation. Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public long MessageId { get; set; }

    /// <summary>
    /// The Opcenter Dictionaries field.
    /// </summary>
    public List<MsgQueueDictionary>? Dictionaries { get; set; }
}
