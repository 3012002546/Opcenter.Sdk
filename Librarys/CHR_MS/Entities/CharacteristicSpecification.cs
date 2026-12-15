using Opcenter.Sdk.Librarys.CHR_MS.Reading;

namespace Opcenter.Sdk.Librarys.CHR_MS.Entities;

/// <summary>
/// Contains general information of a Characteristc
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class CharacteristicSpecification : Entity<CharacteristicSpecification>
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
    public bool? IsCurrent { get; set; }

    /// <summary>
    /// Name of the Characteristic Specification.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Natural Identifier of the Characteristic Specification. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Unique Identifier of the Characteristic Specification. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string UId { get; set; } = string.Empty;

    /// <summary>
    /// Description of the Characteristic Specification.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Criticality of the Characteristic Specification. Maximum length: 255
    /// </summary>
    public string? CriticalityNId { get; set; }

    /// <summary>
    /// Type of the Characteristic Specification.
    /// </summary>
    public CharacteristicType? Type { get; set; }

    /// <summary>
    /// Context of the Characteristic Specification.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.CHR_MS.Reading.CharacteristicContext? Context { get; set; }

    /// <summary>
    /// The Opcenter FailureReferences field.
    /// </summary>
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<FailureReference>? FailureReferences { get; set; }

    /// <summary>
    /// The Opcenter CharacteristicRepresentations field.
    /// </summary>
    [PublishedIn(OpcenterApps.PICore, OpcenterApps.Sampling, OpcenterApps.WorkInstruction)]
    public List<CharacteristicRepresentation>? CharacteristicRepresentations { get; set; }

    /// <summary>
    /// The Opcenter CharacterisicFailureAssociations field.
    /// </summary>
    [PublishedIn(OpcenterApps.QEMigration, OpcenterApps.WorkInstruction)]
    public List<CharacteristicFailureAssociation>? CharacterisicFailureAssociations { get; set; }
}
