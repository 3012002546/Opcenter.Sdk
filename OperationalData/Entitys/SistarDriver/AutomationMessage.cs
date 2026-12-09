namespace Opcenter.Sdk.OperationalData.Entitys.SistarDriver;

/// <summary>
/// Represents a message persisted on database.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public class AutomationMessage : Entity<AutomationMessage>
{
    /// <summary>
    /// The unique identifier of the message request. Maximum length: 516 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string MessageRequestId { get; set; } = string.Empty;

    /// <summary>
    /// The unique identifier of the registration target of the message. Maximum length: 516 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string AutomationIdentifier { get; set; } = string.Empty;

    /// <summary>
    /// The action of the message. Maximum length: Max
    /// </summary>
    public string? MessageAction { get; set; }

    /// <summary>
    /// A correlation identifier between an object in MES and the batch in BRAUMAT/SISTAR. Maximum length: Max
    /// </summary>
    public string? CorrelationId { get; set; }

    /// <summary>
    /// The User who optionally initiated the request. Maximum length: Max
    /// </summary>
    public string? User { get; set; }
}
