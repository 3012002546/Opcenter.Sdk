using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.TSK_MS.Entities;

/// <summary>
/// The common relationship between a TaskDefinition and its extensions.
/// </summary>
public interface ITaskDefinitionFacet : IFacet
{
    /// <summary>
    /// The TaskDefinition owning the facet.
    /// </summary>
    TaskDefinition? TaskDefinition { get; }

    /// <summary>
    /// The identifier of the owning TaskDefinition.
    /// </summary>
    Guid? TaskDefinition_Id { get; }
}

/// <summary>
/// Base type for facets attached to a TaskDefinition.
/// </summary>
public class TaskDefinitionFacet : Facet<TaskDefinition>, ITaskDefinitionFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public TaskDefinition? TaskDefinition => Parent;

    /// <inheritdoc />
    public Guid? TaskDefinition_Id => ParentId;
}
