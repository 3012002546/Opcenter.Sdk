namespace Opcenter.Sdk.OperationalData.Entitys.PICore_OP;

/// <summary>
/// Defines a Work Order Operation Inspection Requirement for a specific material.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkOrderOperationInspectionRequirement : Entity<WorkOrderOperationInspectionRequirement>
{
    /// <summary>
    /// The natural identifier of the Characteristic Representation. A Quality Characteristic and Inspection
    /// Definition together make a Characteristic Representation Maximum length: 255
    /// </summary>
    public string? CharacteristicRepresentationNId { get; set; }

    /// <summary>
    /// The Revision of the Characteristic Representation.
    /// </summary>
    public string? CharacteristicRepresentationRevision { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public global::Opcenter.Sdk.OperationalData.Entitys.UDM_OP.Apps.PICore.WorkOrderOperationMaterialRequirement? WorkOrderOperationMaterialRequirement { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperationMaterialRequirement.
    /// </summary>
    public Guid? WorkOrderOperationMaterialRequirement_Id { get; set; }
}
