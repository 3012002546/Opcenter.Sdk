namespace Opcenter.Sdk.OperationalData.Entitys.IN_MSG_OP;

/// <summary>
/// This dictionary will be used to fill the parameter values ??of a Message.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public class MsgQueueDictionary : Entity<MsgQueueDictionary>
{
    /// <summary>
    /// The natural key identifier of the Dictionary. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the parameter. Maximum length: 255
    /// </summary>
    public string? DictionaryValue { get; set; }

    /// <summary>
    /// Composition: A navigation property to access the related entity.
    /// </summary>
    public MsgQueue? MsgQueue { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MsgQueue.
    /// </summary>
    public Guid? MsgQueue_Id { get; set; }
}
