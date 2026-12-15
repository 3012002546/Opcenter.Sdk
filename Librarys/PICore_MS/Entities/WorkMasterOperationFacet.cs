using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// The common relationship between a WorkMasterOperation and its extensions.
/// </summary>
public interface IWorkMasterOperationFacet : IFacet
{
    /// <summary>
    /// The WorkMasterOperation owning the facet.
    /// </summary>
    WorkMasterOperation? WorkMasterOperation { get; }

    /// <summary>
    /// The identifier of the owning WorkMasterOperation.
    /// </summary>
    Guid? WorkMasterOperation_Id { get; }
}

/// <summary>
/// Base type for facets attached to a WorkMasterOperation.
/// </summary>
public class WorkMasterOperationFacet : Facet<WorkMasterOperation>, IWorkMasterOperationFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public WorkMasterOperation? WorkMasterOperation => Parent;

    /// <inheritdoc />
    public Guid? WorkMasterOperation_Id => ParentId;
}
