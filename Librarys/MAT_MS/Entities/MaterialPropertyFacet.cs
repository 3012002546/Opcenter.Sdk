using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.MAT_MS.Entities;

/// <summary>
/// The common relationship between a MaterialProperty and its extensions.
/// </summary>
public interface IMaterialPropertyFacet : IFacet
{
    /// <summary>
    /// The MaterialProperty owning the facet.
    /// </summary>
    MaterialProperty? MaterialProperty { get; }

    /// <summary>
    /// The identifier of the owning MaterialProperty.
    /// </summary>
    Guid? MaterialProperty_Id { get; }
}

/// <summary>
/// Base type for facets attached to a MaterialProperty.
/// </summary>
public class MaterialPropertyFacet : Facet<MaterialProperty>, IMaterialPropertyFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public MaterialProperty? MaterialProperty => Parent;

    /// <inheritdoc />
    public Guid? MaterialProperty_Id => ParentId;
}
