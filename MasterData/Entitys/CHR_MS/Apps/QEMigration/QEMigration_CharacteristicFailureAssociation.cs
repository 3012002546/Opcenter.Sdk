namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS.Apps.QEMigration;

/// <summary>
/// Potential failure to be linked to Characteristic Specification.
/// </summary>
[OpcenterApp(OpcenterApps.QEMigration)]
public class QEMigration_CharacteristicFailureAssociation : Entity<QEMigration_CharacteristicFailureAssociation>
{
    /// <summary>
    /// Description of the Characteristic Failure Association.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Name of the Characteristic Failure Association.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Natural Identifier of the Characteristic Failure Association. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public QEMigration_CharacteristicSpecification? CharacteristicSpecification { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CharacteristicSpecification.
    /// </summary>
    public Guid? CharacteristicSpecification_Id { get; set; }
}
