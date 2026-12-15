using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.ALG_OP.Entities;

/// <summary>
/// The common relationship between a ApplicationLog and its extensions.
/// </summary>
public interface IApplicationLogFacet : IFacet
{
    /// <summary>
    /// The ApplicationLog owning the facet.
    /// </summary>
    ApplicationLog? ApplicationLog { get; }

    /// <summary>
    /// The identifier of the owning ApplicationLog.
    /// </summary>
    Guid? ApplicationLog_Id { get; }
}

/// <summary>
/// Base type for facets attached to a ApplicationLog.
/// </summary>
public class ApplicationLogFacet : Facet<ApplicationLog>, IApplicationLogFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public ApplicationLog? ApplicationLog => Parent;

    /// <inheritdoc />
    public Guid? ApplicationLog_Id => ParentId;
}
