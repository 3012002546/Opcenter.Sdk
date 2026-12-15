using Opcenter.Sdk.Librarys.MAT_OP.Entities;

namespace Opcenter.Sdk.Librarys.PIMaterial_OP.Facets;

/// <summary>
/// The MaterialLotProcessAdditionalProperties facet published by PIMaterial_OP for MaterialLot.
/// </summary>
public interface IMaterialLotProcessAdditionalProperties : IMaterialLotFacet
{
    /// <summary>
    /// The Density of the Material of the Material Lot.
    /// </summary>
    decimal? Density { get; }

    /// <summary>
    /// The Potency of the Material of the Material Lot.
    /// </summary>
    decimal? Potency { get; }

    /// <summary>
    /// This is the date at which the Material Lot expires.
    /// </summary>
    DateTimeOffset? ExpiryDate { get; }

    /// <summary>
    /// This is the date after which the Material Lot must not be used anymore.
    /// </summary>
    DateTimeOffset? LDU { get; }
}

/// <summary>
/// The PIMaterial_OP extension of MaterialLot.
/// </summary>
public sealed class MaterialLotProcessAdditionalProperties : MaterialLotFacet, IMaterialLotProcessAdditionalProperties
{
    /// <inheritdoc />
    public decimal? Density { get; set; }

    /// <inheritdoc />
    public decimal? Potency { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? ExpiryDate { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? LDU { get; set; }
}
