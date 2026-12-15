using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.MAT_MS.Entities;

/// <summary>
/// The common relationship between a Material and its extensions.
/// </summary>
public interface IMaterialFacet : IFacet
{
    /// <summary>
    /// The Material owning the facet.
    /// </summary>
    Material? Material { get; }

    /// <summary>
    /// The identifier of the owning Material.
    /// </summary>
    Guid? Material_Id { get; }
}

/// <summary>
/// Base type for facets attached to a Material.
/// </summary>
public class MaterialFacet : Facet<Material>, IMaterialFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public Material? Material => Parent;

    /// <inheritdoc />
    public Guid? Material_Id => ParentId;
}
