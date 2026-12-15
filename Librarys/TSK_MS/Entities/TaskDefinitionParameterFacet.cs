using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.TSK_MS.Entities;

/// <summary>
/// The common relationship between a TaskDefinitionParameter and its extensions.
/// </summary>
public interface ITaskDefinitionParameterFacet : IFacet
{
    /// <summary>
    /// The TaskDefinitionParameter owning the facet.
    /// </summary>
    TaskDefinitionParameter? TaskDefinitionParameter { get; }

    /// <summary>
    /// The identifier of the owning TaskDefinitionParameter.
    /// </summary>
    Guid? TaskDefinitionParameter_Id { get; }
}

/// <summary>
/// Base type for facets attached to a TaskDefinitionParameter.
/// </summary>
public class TaskDefinitionParameterFacet : Facet<TaskDefinitionParameter>, ITaskDefinitionParameterFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public TaskDefinitionParameter? TaskDefinitionParameter => Parent;

    /// <inheritdoc />
    public Guid? TaskDefinitionParameter_Id => ParentId;
}
