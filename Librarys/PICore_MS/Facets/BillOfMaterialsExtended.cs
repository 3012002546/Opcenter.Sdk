using Opcenter.Sdk.Librarys.UDM_MS.Entities;

namespace Opcenter.Sdk.Librarys.PICore_MS.Facets;

/// <summary>
/// The BillOfMaterialsExtended facet published by PICore_MS for BillOfMaterials.
/// </summary>
public interface IBillOfMaterialsExtended : IBillOfMaterialsFacet
{
    /// <summary>
    /// The natural identifier of the Material Group the Material belongs to. Maximum length: 255
    /// </summary>
    string? MaterialGroupNId { get; }

    /// <summary>
    /// The natural identifier of the Material. Maximum length: 255
    /// </summary>
    string? MaterialNId { get; }

    /// <summary>
    /// The revision of the Material. If this field is empty, the current revision of the Material is used.
    /// </summary>
    string? MaterialRevision { get; }
}

/// <summary>
/// The PICore_MS extension of BillOfMaterials.
/// </summary>
public sealed class BillOfMaterialsExtended : BillOfMaterialsFacet, IBillOfMaterialsExtended
{
    /// <inheritdoc />
    public string? MaterialGroupNId { get; set; }

    /// <inheritdoc />
    public string? MaterialNId { get; set; }

    /// <inheritdoc />
    public string? MaterialRevision { get; set; }
}
