namespace Opcenter.Sdk.Librarys.DEF_MAT_MS.Entities;

/// <summary>
/// Failure Material Association
/// </summary>
[OpcenterApp(OpcenterApps.DefectMaterial)]
public class DefectMaterial_FailureMaterialAssociation : Entity<DefectMaterial_FailureMaterialAssociation>
{
    /// <summary>
    /// The natural key identifier of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// Defines relationship between Failure and Material
    /// </summary>
    public global::Opcenter.Sdk.Librarys.DEF_MS.Entities.Failure? Failure { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Failure.
    /// </summary>
    public Guid? Failure_Id { get; set; }
}
