using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_MS.Entities;

/// <summary>
/// The common relationship between a BillOfMaterials and its extensions.
/// </summary>
public interface IBillOfMaterialsFacet : IFacet
{
    /// <summary>
    /// The BillOfMaterials owning the facet.
    /// </summary>
    BillOfMaterials? BillOfMaterials { get; }

    /// <summary>
    /// The identifier of the owning BillOfMaterials.
    /// </summary>
    Guid? BillOfMaterials_Id { get; }
}

/// <summary>
/// Base type for facets attached to a BillOfMaterials.
/// </summary>
public class BillOfMaterialsFacet : Facet<BillOfMaterials>, IBillOfMaterialsFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public BillOfMaterials? BillOfMaterials => Parent;

    /// <inheritdoc />
    public Guid? BillOfMaterials_Id => ParentId;
}
