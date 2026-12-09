using Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS.Apps.QEMigration;

/// <summary>
/// Contains general information of a Characteristic Specification
/// </summary>
[OpcenterApp(OpcenterApps.QEMigration)]
public class QEMigration_CharacteristicSpecification : Entity<QEMigration_CharacteristicSpecification>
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
    public CharacteristicType Type { get; set; }

    /// <summary>
    /// Context of the Characteristic Specification.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Reading.CharacteristicContext Context { get; set; }

    /// <summary>
    /// The Opcenter CharacterisicFailureAssociations field.
    /// </summary>
    public List<QEMigration_CharacteristicFailureAssociation>? CharacterisicFailureAssociations { get; set; }
}
