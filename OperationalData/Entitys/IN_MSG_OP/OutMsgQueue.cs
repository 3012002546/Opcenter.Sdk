namespace Opcenter.Sdk.OperationalData.Entitys.IN_MSG_OP;

/// <summary>
/// This entity will be used to store automation outbound messages.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public class OutMsgQueue : Entity<OutMsgQueue>
{
    /// <summary>
    /// Timestamp of the message.
    /// </summary>
    public DateTimeOffset? TimeStamp { get; set; }

    /// <summary>
    /// The natural key identifier of automation node instance. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string SourceInstance { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of automation node type. Maximum length: 255
    /// </summary>
    public string? MessageType { get; set; }

    /// <summary>
    /// Message status. Maximum length: 255
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Identifier of the message exchanged with the automation. Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public long MessageId { get; set; }
}
