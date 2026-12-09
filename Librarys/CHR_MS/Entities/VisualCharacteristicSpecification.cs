using Opcenter.Sdk.Librarys.CHR_MS.Reading;

namespace Opcenter.Sdk.Librarys.CHR_MS.Entities;

/// <summary>
/// Represents a Visual Characteristic.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class VisualCharacteristicSpecification : Entity<VisualCharacteristicSpecification>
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
    /// The Opcenter Name field.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter NId field.
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The Opcenter UId field.
    /// </summary>
    public string? UId { get; set; }

    /// <summary>
    /// The Opcenter Description field.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter CriticalityNId field.
    /// </summary>
    public string? CriticalityNId { get; set; }

    /// <summary>
    /// The Opcenter Type field.
    /// </summary>
    public CharacteristicType Type { get; set; }

    /// <summary>
    /// The Opcenter Context field.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.CHR_MS.Reading.CharacteristicContext Context { get; set; }

    /// <summary>
    /// The Opcenter FailureReferences field.
    /// </summary>
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<FailureReference>? FailureReferences { get; set; }

    /// <summary>
    /// The Opcenter CharacteristicRepresentations field.
    /// </summary>
    [PublishedIn(OpcenterApps.Sampling, OpcenterApps.WorkInstruction)]
    public List<CharacteristicRepresentation>? CharacteristicRepresentations { get; set; }

    /// <summary>
    /// The Opcenter CharacterisicFailureAssociations field.
    /// </summary>
    [PublishedIn(OpcenterApps.QEMigration, OpcenterApps.WorkInstruction)]
    public List<CharacteristicFailureAssociation>? CharacterisicFailureAssociations { get; set; }

    /// <summary>
    /// The number of rows in whch the sketch is divided for
    /// </summary>
    public int? SketchRows { get; set; }

    /// <summary>
    /// The number of columns sketch is divided for
    /// </summary>
    public int? SketchColumns { get; set; }

    /// <summary>
    /// The sketch mime type Maximum length: 255
    /// </summary>
    public string? SketchMimeType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Sketch.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.Foundation.File? Sketch_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Sketch_Id.
    /// </summary>
    public Guid? Sketch_Id_Id { get; set; }
}
