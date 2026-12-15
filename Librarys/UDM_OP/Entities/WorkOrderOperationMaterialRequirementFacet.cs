using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// The common relationship between a WorkOrderOperationMaterialRequirement and its extensions.
/// </summary>
public interface IWorkOrderOperationMaterialRequirementFacet : IFacet
{
    /// <summary>
    /// The WorkOrderOperationMaterialRequirement owning the facet.
    /// </summary>
    WorkOrderOperationMaterialRequirement? WorkOrderOperationMaterialRequirement { get; }

    /// <summary>
    /// The identifier of the owning WorkOrderOperationMaterialRequirement.
    /// </summary>
    Guid? WorkOrderOperationMaterialRequirement_Id { get; }
}

/// <summary>
/// Base type for facets attached to a WorkOrderOperationMaterialRequirement.
/// </summary>
public class WorkOrderOperationMaterialRequirementFacet : Facet<WorkOrderOperationMaterialRequirement>, IWorkOrderOperationMaterialRequirementFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public WorkOrderOperationMaterialRequirement? WorkOrderOperationMaterialRequirement => Parent;

    /// <inheritdoc />
    public Guid? WorkOrderOperationMaterialRequirement_Id => ParentId;
}
