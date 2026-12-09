namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Defines a lifecycle.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class StateMachine : Entity<StateMachine>
{
    /// <summary>
    /// The natural key identifier of the State Machine.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Flag that defines the visibility of the entity. If set to true, the entity is not
    /// displayed within the configuration environment.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool IsHidden { get; set; }

    /// <summary>
    /// The name assigned to the State Machine.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the State Machine.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Flag indicating if the State Machine has been created by the system. If set to true, the
    /// State Machine cannot be deleted.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool IsSystemDefined { get; set; }
}
