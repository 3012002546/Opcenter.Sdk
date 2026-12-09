namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS.Apps.Sampling;

/// <summary>
/// Represents the Operation that has to be executed in order to perform a quality activity.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public class InspectionOperation : Entity<InspectionOperation>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool IsCurrent { get; set; }

    /// <summary>
    /// Natural Identifier of the Inspection Operation. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Name of the Inspection Operation. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Description of the Inspection Operation. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Composition that represents the linked Inspection Operation for a Characteristic Representation, if
    /// any.
    /// </summary>
    public List<CharacteristicRepresentation>? CharacteristicRepresentations { get; set; }
}
