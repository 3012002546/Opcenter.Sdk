namespace Opcenter.Sdk.MasterData.Entitys.PICore_MS;

/// <summary>
/// This entity is define the relation with Work Master operation Material Specification
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OperationMaterialSpecificationInspectionDefinition : Entity<OperationMaterialSpecificationInspectionDefinition>
{
    /// <summary>
    /// The natural identifier of the Characteristic Representation (Inspection Definition). Maximum length:
    /// 255
    /// </summary>
    public string? CharacteristicRepresentationNId { get; set; }

    /// <summary>
    /// The revision of the Characteristic Representation (Inspection Definition). Maximum length: 255
    /// </summary>
    public string? CharacteristicRepresentationRevision { get; set; }

    /// <summary>
    /// Stores the details of the Inspection Definition (Sample Definition) associated with the Work Master
    /// Operation for a specific Material.
    /// </summary>
    public OperationMaterialSpecification? MaterialSpecification { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MaterialSpecification.
    /// </summary>
    public Guid? MaterialSpecification_Id { get; set; }
}
