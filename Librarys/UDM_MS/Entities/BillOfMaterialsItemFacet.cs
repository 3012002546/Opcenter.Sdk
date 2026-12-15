using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_MS.Entities;

/// <summary>
/// The common relationship between a BillOfMaterialsItem and its extensions.
/// </summary>
public interface IBillOfMaterialsItemFacet : IFacet
{
    /// <summary>
    /// The BillOfMaterialsItem owning the facet.
    /// </summary>
    BillOfMaterialsItem? BillOfMaterialsItem { get; }

    /// <summary>
    /// The identifier of the owning BillOfMaterialsItem.
    /// </summary>
    Guid? BillOfMaterialsItem_Id { get; }
}

/// <summary>
/// Base type for facets attached to a BillOfMaterialsItem.
/// </summary>
public class BillOfMaterialsItemFacet : Facet<BillOfMaterialsItem>, IBillOfMaterialsItemFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public BillOfMaterialsItem? BillOfMaterialsItem => Parent;

    /// <inheritdoc />
    public Guid? BillOfMaterialsItem_Id => ParentId;
}
