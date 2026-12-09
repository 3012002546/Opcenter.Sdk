using QEMigration_CharacteristicFailureAssociation = Opcenter.Sdk.Librarys.CHR_MS.Entities.CharacteristicFailureAssociation;
using QEMigration_CharacteristicSpecification = Opcenter.Sdk.Librarys.CHR_MS.Entities.CharacteristicSpecification;
using QEMigration_VisualCharacteristicSpecification = Opcenter.Sdk.Librarys.CHR_MS.Entities.VisualCharacteristicSpecification;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the QEMigration App.
/// </summary>
public static class QEMigrationApp
{
    /// <summary>
    /// Queries the QEMigration_CharacteristicFailureAssociation entity set.
    /// </summary>
    public static ODataEntitySet<QEMigration_CharacteristicFailureAssociation> CharacteristicFailureAssociations { get; } = new(OpcenterApps.QEMigration, nameof(QEMigration_CharacteristicFailureAssociation));

    /// <summary>
    /// Queries the QEMigration_CharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<QEMigration_CharacteristicSpecification> CharacteristicSpecifications { get; } = new(OpcenterApps.QEMigration, nameof(QEMigration_CharacteristicSpecification));

    /// <summary>
    /// Queries the QEMigration_VisualCharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<QEMigration_VisualCharacteristicSpecification> VisualCharacteristicSpecifications { get; } = new(OpcenterApps.QEMigration, nameof(QEMigration_VisualCharacteristicSpecification));
}
