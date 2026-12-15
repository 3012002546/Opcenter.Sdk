using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_RF.Entities;

/// <summary>
/// Defines an allowed change of status between a source Status and a target Status, belonging
/// to the same Status Machine.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class StatusTransition : Entity<StatusTransition>
{
    /// <summary>
    /// Flag that defines if an event is raised, when the transition occurs.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? DoRaiseEvent { get; set; }

    /// <summary>
    /// Flag that defines the visibility of the entity. If set to true, the entity is not
    /// displayed within the configuration environment.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsHidden { get; set; }

    /// <summary>
    /// Flag indicating if the Status Transition has been created by the system. If set to true,
    /// the Status Transition cannot be deleted.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// Defines the action to move from source Status to target Status.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string Verb { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by TargetStatus.
    /// </summary>
    public Guid? TargetStatus_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by SourceStatus.
    /// </summary>
    public Guid? SourceStatus_Id { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public Status? TargetStatus { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    /// <remarks>
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public Status? SourceStatus { get; set; }

    /// <summary>
    /// The logical deletion value of the related Status used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? TargetStatus_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related Status used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? SourceStatus_IsDeleted { get; set; }
}
