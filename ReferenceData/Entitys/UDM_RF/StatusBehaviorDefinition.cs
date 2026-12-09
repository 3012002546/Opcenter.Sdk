namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Defines a business relevant behavior of a Status belonging to a State Machine.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class StatusBehaviorDefinition : Entity<StatusBehaviorDefinition>
{
    /// <summary>
    /// The name assigned to the Status Behavior Definition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Status Behavior Definition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Status Behavior Definition.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<Status>? Statuses { get; set; }
}
