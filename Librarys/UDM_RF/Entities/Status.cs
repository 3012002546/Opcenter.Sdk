using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_RF.Entities;

/// <summary>
/// Defines a state in the lifecycle.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class Status : Entity<Status>
{
    /// <summary>
    /// Flag that defines the visibility of the entity. If set to true, the entity is not
    /// displayed within the configuration environment.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsHidden { get; set; }

    /// <summary>
    /// The name assigned to the Status.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Status.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The color assigned to the Status (in hex code, for example #DF0000).
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Color { get; set; }

    /// <summary>
    /// Flag indicating if the Status has been created by the system. If set to true, the Status
    /// cannot be deleted
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// The natural key identifier of the Status. It is inherited from the related Status
    /// Definition.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Flag indicating if the Status is the starting one for the current State Machine.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsInitial { get; set; }

    /// <summary>
    /// The outcome associated to the Status.
    /// </summary>
    public StatusesOutcome? Outcome { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by StateMachine.
    /// </summary>
    public Guid? StateMachine_Id { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public StateMachine? StateMachine { get; set; }

    /// <summary>
    /// The logical deletion value of the related StateMachine used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? StateMachine_IsDeleted { get; set; }
}
