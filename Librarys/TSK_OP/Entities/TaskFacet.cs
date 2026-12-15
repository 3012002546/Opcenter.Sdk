using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.TSK_OP.Entities;

/// <summary>
/// The common relationship between a Task and its extensions.
/// </summary>
public interface ITaskFacet : IFacet
{
    /// <summary>
    /// The Task owning the facet.
    /// </summary>
    Task? Task { get; }

    /// <summary>
    /// The identifier of the owning Task.
    /// </summary>
    Guid? Task_Id { get; }
}

/// <summary>
/// Base type for facets attached to a Task.
/// </summary>
public class TaskFacet : Facet<Task>, ITaskFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public Task? Task => Parent;

    /// <inheritdoc />
    public Guid? Task_Id => ParentId;
}
