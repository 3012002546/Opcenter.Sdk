using Opcenter.Sdk.Librarys.CHR_MS.Reading;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.CHR_MS.Entities;

/// <summary>
/// Represents a Variable Characteristic.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class VariableCharacteristicSpecification : Entity<VariableCharacteristicSpecification>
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
    public List<CharacteristicRepresentation>? CharacteristicRepresentations { get; set; }

    /// <summary>
    /// The Opcenter CharacterisicFailureAssociations field.
    /// </summary>
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<CharacteristicFailureAssociation>? CharacterisicFailureAssociations { get; set; }

    /// <summary>
    /// Upper Tolerance for Variable Characteristic value
    /// </summary>
    public QuantityType? LowerTolerance { get; set; }

    /// <summary>
    /// Upper Tolerance for Variable Characteristic value
    /// </summary>
    public QuantityType? UpperTolerance { get; set; }

    /// <summary>
    /// Nominal Value of the Variable Characteristic Specification.
    /// </summary>
    public QuantityType? NominalValue { get; set; }
}
