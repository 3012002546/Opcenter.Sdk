namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Defines a sort of template for the creation of a Status.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class StatusDefinition : Entity<StatusDefinition>
{
    /// <summary>
    /// The natural key identifier of the Status Definition.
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
    /// The name assigned to the Status Definition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Status Definition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The color assigned to the Status Definition (in hex code, for example #DF0000).
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Color { get; set; }

    /// <summary>
    /// Flag indicating if the Status Definition has been created by the system. If set to true,
    /// the Status Definition cannot be deleted.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool IsSystemDefined { get; set; }

    /// <summary>
    /// The outcome associated to the Status Definition.
    /// </summary>
    public StatusesOutcome Outcome { get; set; }
}
