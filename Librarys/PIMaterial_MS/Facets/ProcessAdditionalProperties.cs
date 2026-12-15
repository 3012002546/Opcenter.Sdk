using Opcenter.Sdk.Librarys.MAT_MS.Entities;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.PIMaterial_MS.Facets;

/// <summary>
/// The ProcessAdditionalProperties facet published by PIMaterial_MS for Material.
/// </summary>
public interface IProcessAdditionalProperties : IMaterialFacet
{
    /// <summary>
    /// A percentage value, related to the Material Quantity, that defines margins of acceptance related to
    /// the Material usage.
    /// </summary>
    decimal? Tolerance { get; }

    /// <summary>
    /// A decimal value representing a measure of how dense is the Material.
    /// </summary>
    decimal? Density { get; }

    /// <summary>
    /// A percentage value representing a measure of the Material activity when being used.
    /// </summary>
    decimal? Potency { get; }

    /// <summary>
    /// A decimal value that specifies the validity duration of the Material.
    /// </summary>
    QuantityType? Validity { get; }

    /// <summary>
    /// A decimal value defining the lapse of time during which a Material sample can be used.
    /// </summary>
    QuantityType? UseBefore { get; }

    /// <summary>
    /// TRUE to label the Material as always available, when scheduling a Work Order Operation based on
    /// required Materials availability. FALSE, otherwise. Default: false
    /// </summary>
    bool? InfiniteCapacity { get; }
}

/// <summary>
/// The PIMaterial_MS extension of Material.
/// </summary>
public sealed class ProcessAdditionalProperties : MaterialFacet, IProcessAdditionalProperties
{
    /// <inheritdoc />
    public decimal? Tolerance { get; set; }

    /// <inheritdoc />
    public decimal? Density { get; set; }

    /// <inheritdoc />
    public decimal? Potency { get; set; }

    /// <inheritdoc />
    public QuantityType? Validity { get; set; }

    /// <inheritdoc />
    public QuantityType? UseBefore { get; set; }

    /// <inheritdoc />
    public bool? InfiniteCapacity { get; set; }
}
