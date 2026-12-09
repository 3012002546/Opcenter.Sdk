namespace Opcenter.Sdk.Librarys.DEF_EQU_MS.Entities;

/// <summary>
/// Defines the relationship between a Failure and Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.DefectEquipment)]
public class DefectEquipment_FailureEquipmentConfigurationAssociation : Entity<DefectEquipment_FailureEquipmentConfigurationAssociation>
{
    /// <summary>
    /// The natural key identifier of the Equipment Configuration. Maximum length: 255
    /// </summary>
    public string? EquipmentConfigurationNId { get; set; }

    /// <summary>
    /// Defines relationship between Failure and Equipment.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.DEF_MS.Entities.Failure? Failure { get; set; }

    /// <summary>
    /// Defines relationship between FailureEquipmentConfigurationAssociation and Equipment.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentConfiguration? Equipment { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Failure.
    /// </summary>
    public Guid? Failure_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Equipment.
    /// </summary>
    public Guid? Equipment_Id { get; set; }
}
