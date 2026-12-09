namespace Opcenter.Sdk.OperationalData.Entitys.ProductionHistory_OP;

/// <summary>
/// Stores all the details related to a Production History Record, such as the source that generated the
/// record, the action that triggered the record, the logged in user details and much more.
/// </summary>
[OpcenterApp(OpcenterApps.ProductionHistory)]
public class ProductionHistoryRecord : Entity<ProductionHistoryRecord>
{
    /// <summary>
    /// The type of the source that generated the message. For example, Material Tracking Unit or Material Lot
    /// or any entity. Maximum length: 512
    /// </summary>
    public string? SourceEntityType { get; set; }

    /// <summary>
    /// The natural identifier of the source that generated the message. Maximum length: 512
    /// </summary>
    public string? SourceNId { get; set; }

    /// <summary>
    /// A term that corresponds to the reason for triggering a transaction. The term is defined in the code
    /// for a respective transaction. For example: An action is defined as Create in the code for a create
    /// transaction, of a Sample or a Work Order or any. Maximum length: 255
    /// </summary>
    public string? Action { get; set; }

    /// <summary>
    /// The command that generated the production history record. Maximum length: 512
    /// </summary>
    public string? CommandName { get; set; }

    /// <summary>
    /// The details of the logged in user. Maximum length: 512
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// The full name of the logged in user. Maximum length: 512
    /// </summary>
    public string? UserFullName { get; set; }

    /// <summary>
    /// The system time at which production history record is generated.
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// The actual message in default or English language. The message stored in this property is a long
    /// message. Maximum length: Max
    /// </summary>
    public string? ArchivedMessage { get; set; }

    /// <summary>
    /// The equipment associated with the entity in focus. Maximum length: 512
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Name of Functional Block or App or Extension App that owns the Production History Record. Maximum
    /// length: 510
    /// </summary>
    public string? Owner { get; set; }

    /// <summary>
    /// The parameters of Application Log (in Key Value form) stored in JSON format. Maximum length: Max
    /// </summary>
    public string? JsonParameters { get; set; }

    /// <summary>
    /// The actual message in default or English language. The message stored in this property is a short
    /// message. Maximum length: 255
    /// </summary>
    public string? ArchivedShortMessage { get; set; }

    /// <summary>
    /// The identifier of the source that generated the message.
    /// </summary>
    public Guid SourceId { get; set; }

    /// <summary>
    /// The identifier of the production history record.
    /// </summary>
    public int MessageId { get; set; }

    /// <summary>
    /// The Opcenter PHRUpdates field.
    /// </summary>
    public List<ProductionHistoryRecordUpdateDetails>? PHRUpdates { get; set; }

    /// <summary>
    /// The Opcenter ContextFields field.
    /// </summary>
    public List<ContextFields>? ContextFields { get; set; }
}
