namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Defines a template for the Status Transition entities.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class StatusTransitionDefinition : Entity<StatusTransitionDefinition>
{
    /// <summary>
    /// Defines the Action to move from one Status to another.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string Verb { get; set; } = string.Empty;

    /// <summary>
    /// Flag that defines the visibility of the entity. If set to true, the entity is not
    /// displayed within the configuration environment.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool IsHidden { get; set; }

    /// <summary>
    /// Flag indicating if the Status Transition has been created by the system. If set to true,
    /// the Status Transition Definition cannot be deleted.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool IsSystemDefined { get; set; }
}
