using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// The common relationship between a WorkOrderOperationParameterSpecification and its extensions.
/// </summary>
public interface IWorkOrderOperationParameterSpecificationFacet : IFacet
{
    /// <summary>
    /// The WorkOrderOperationParameterSpecification owning the facet.
    /// </summary>
    WorkOrderOperationParameterSpecification? WorkOrderOperationParameterSpecification { get; }

    /// <summary>
    /// The identifier of the owning WorkOrderOperationParameterSpecification.
    /// </summary>
    Guid? WorkOrderOperationParameterSpecification_Id { get; }
}

/// <summary>
/// Base type for facets attached to a WorkOrderOperationParameterSpecification.
/// </summary>
public class WorkOrderOperationParameterSpecificationFacet : Facet<WorkOrderOperationParameterSpecification>, IWorkOrderOperationParameterSpecificationFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public WorkOrderOperationParameterSpecification? WorkOrderOperationParameterSpecification => Parent;

    /// <inheritdoc />
    public Guid? WorkOrderOperationParameterSpecification_Id => ParentId;
}
