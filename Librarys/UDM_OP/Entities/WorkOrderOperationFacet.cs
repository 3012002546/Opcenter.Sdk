using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// The common relationship between a WorkOrderOperation and its extensions.
/// </summary>
public interface IWorkOrderOperationFacet : IFacet
{
    /// <summary>
    /// The WorkOrderOperation owning the facet.
    /// </summary>
    WorkOrderOperation? WorkOrderOperation { get; }

    /// <summary>
    /// The identifier of the owning WorkOrderOperation.
    /// </summary>
    Guid? WorkOrderOperation_Id { get; }
}

/// <summary>
/// Base type for facets attached to a WorkOrderOperation.
/// </summary>
public class WorkOrderOperationFacet : Facet<WorkOrderOperation>, IWorkOrderOperationFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public WorkOrderOperation? WorkOrderOperation => Parent;

    /// <inheritdoc />
    public Guid? WorkOrderOperation_Id => ParentId;
}
