using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.TSK_OP.Entities;

/// <summary>
/// The common relationship between a TaskParameter and its extensions.
/// </summary>
public interface ITaskParameterFacet : IFacet
{
    /// <summary>
    /// The TaskParameter owning the facet.
    /// </summary>
    TaskParameter? TaskParameter { get; }

    /// <summary>
    /// The identifier of the owning TaskParameter.
    /// </summary>
    Guid? TaskParameter_Id { get; }
}

/// <summary>
/// Base type for facets attached to a TaskParameter.
/// </summary>
public class TaskParameterFacet : Facet<TaskParameter>, ITaskParameterFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public TaskParameter? TaskParameter => Parent;

    /// <inheritdoc />
    public Guid? TaskParameter_Id => ParentId;
}
