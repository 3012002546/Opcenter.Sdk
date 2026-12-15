using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// The common relationship between a WorkOrder and its extensions.
/// </summary>
public interface IWorkOrderFacet : IFacet
{
    /// <summary>
    /// The WorkOrder owning the facet.
    /// </summary>
    WorkOrder? WorkOrder { get; }

    /// <summary>
    /// The identifier of the owning WorkOrder.
    /// </summary>
    Guid? WorkOrder_Id { get; }
}

/// <summary>
/// Base type for facets attached to a WorkOrder.
/// </summary>
public class WorkOrderFacet : Facet<WorkOrder>, IWorkOrderFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public WorkOrder? WorkOrder => Parent;

    /// <inheritdoc />
    public Guid? WorkOrder_Id => ParentId;
}
