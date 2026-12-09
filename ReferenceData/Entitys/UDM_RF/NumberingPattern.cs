namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Defines the numbering pattern to autogenerate values for a property of an entity which is
/// exposed from an App.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class NumberingPattern : Entity<NumberingPattern>
{
    /// <summary>
    /// The natural key identifier of the Numbering Pattern.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Numbering Pattern.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Numbering Pattern.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the entity. For example, Material.MaterialLot for the
    /// entity MaterialLot exposed from the Material App.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string EntityTypeNId { get; set; } = string.Empty;

    /// <summary>
    /// The property of the Entity exposed from a particular App for which the Numbering Pattern
    /// will be created.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? DestinationProperty { get; set; }
}
