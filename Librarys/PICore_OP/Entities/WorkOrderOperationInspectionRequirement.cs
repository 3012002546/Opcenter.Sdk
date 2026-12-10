using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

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
    public global::Opcenter.Sdk.Librarys.UDM_OP.Entities.WorkOrderOperationMaterialRequirement? WorkOrderOperationMaterialRequirement { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperationMaterialRequirement.
    /// </summary>
    public Guid? WorkOrderOperationMaterialRequirement_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkOrderOperationMaterialRequirement used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrderOperationMaterialRequirement_IsDeleted { get; set; }
}
