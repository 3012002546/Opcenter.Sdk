using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// The common relationship between a MaterialLot and its extensions.
/// </summary>
public interface IMaterialLotFacet : IFacet
{
    /// <summary>
    /// The MaterialLot owning the facet.
    /// </summary>
    MaterialLot? MaterialLot { get; }

    /// <summary>
    /// The identifier of the owning MaterialLot.
    /// </summary>
    Guid? MaterialLot_Id { get; }
}

/// <summary>
/// Base type for facets attached to a MaterialLot.
/// </summary>
public class MaterialLotFacet : Facet<MaterialLot>, IMaterialLotFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public MaterialLot? MaterialLot => Parent;

    /// <inheritdoc />
    public Guid? MaterialLot_Id => ParentId;
}
