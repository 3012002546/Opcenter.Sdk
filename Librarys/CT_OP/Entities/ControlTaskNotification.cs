using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CT_OP.Entities;

/// <summary>
/// Represents a set of error codes and alerts that are collected during a SIMATIC BATCH Task (SBTask)
/// execution. It is linked to the SIMATIC IT UAF Task entity.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public class ControlTaskNotification : Entity<ControlTaskNotification>
{
    /// <summary>
    /// The SIMATIC IT UAF Task to which the error codes refer.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.TSK_OP.Entities.Task? Task { get; set; }

    /// <summary>
    /// The action that has caused the error/alert notification. Maximum length: 255
    /// </summary>
    public string? Action { get; set; }

    /// <summary>
    /// The notification code. Maximum length: 255
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// The notification description. Maximum length: Max
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Time when the notification has occurred.
    /// </summary>
    public DateTimeOffset? TimeStamp { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Task.
    /// </summary>
    public Guid? Task_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Task used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Task_IsDeleted { get; set; }
}
