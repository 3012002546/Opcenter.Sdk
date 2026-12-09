namespace Opcenter.Sdk.Librarys.CHR_MS.Entities;

/// <summary>
/// Represents an Inspection Definition. Inspection Definitions define how Quality Characteristics must be
/// acquired at runtime. One Quality Characteristic can have more Inspection Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class CharacteristicRepresentation : Entity<CharacteristicRepresentation>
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
    /// Name of the Characteristic Representation.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Natural Identifier of the Characteristic Representation. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Flag indicating if the Characteristic Specification is optional
    /// </summary>
    public bool? CanBeSkipped { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public CharacteristicSpecification? CharacteristicSpecification { get; set; }

    /// <summary>
    /// The interval at which the Inspection will be executed, when the Frequency is selected as Part Based.
    /// </summary>
    public decimal? CharacteristicRepresentationFrequencyValue { get; set; }

    /// <summary>
    /// The type of frequency of the Inspection to be performed at runtime.
    /// </summary>
    public CharacteristicRepresentationFrequency? CharacteristicRepresentationFrequency { get; set; }

    /// <summary>
    /// The Inspection will be executed with selected time based mode. Maximum length: 255
    /// </summary>
    public string? TimeBasedScheduleMode { get; set; }

    /// <summary>
    /// The countdown timer which indicates that after this value the timer will expire.
    /// </summary>
    public int? TimeBasedMandatoryInspectionWarningValue { get; set; }

    /// <summary>
    /// The Unit of Measure for the Mandatory Inspection Warning. It can be minute, hour or day.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.CHR_MS.Reading.TimeBasedUoM? TimeBasedMandatoryInspectionWarningUoM { get; set; }

    /// <summary>
    /// The number of samples to be collected for a measure. Default: 1
    /// </summary>
    public int SampleSize { get; set; }

    /// <summary>
    /// The Opcenter CharacteristicRepresentationReferencedMaterials field.
    /// </summary>
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<CharacteristicRepresentationReferencedMaterial>? CharacteristicRepresentationReferencedMaterials { get; set; }

    /// <summary>
    /// The Opcenter CharacteristicRepresentationReferencedEquipmentConfigurations field.
    /// </summary>
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<CharacteristicRepresentationReferencedEquipment>? CharacteristicRepresentationReferencedEquipmentConfigurations { get; set; }

    /// <summary>
    /// The Opcenter InspectionOperations field.
    /// </summary>
    public List<InspectionOperation>? InspectionOperations { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CharacteristicSpecification.
    /// </summary>
    public Guid? CharacteristicSpecification_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CharacteristicRepresentationFrequency.
    /// </summary>
    public Guid? CharacteristicRepresentationFrequency_Id { get; set; }
}
