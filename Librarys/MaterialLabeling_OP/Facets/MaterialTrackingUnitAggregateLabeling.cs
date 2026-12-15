using Opcenter.Sdk.Librarys.MAT_OP.Entities;

namespace Opcenter.Sdk.Librarys.MaterialLabeling_OP.Facets;

/// <summary>
/// The MaterialTrackingUnitAggregateLabeling facet published by MaterialLabeling_OP for
/// MaterialTrackingUnitAggregate.
/// </summary>
public interface IMaterialTrackingUnitAggregateLabeling : IMaterialTrackingUnitAggregateFacet
{
    /// <summary>
    /// The Label NId to use to print a MTU Aggregate Label. Maximum length: 255
    /// </summary>
    string? LabelTemplate { get; }
}

/// <summary>
/// The MaterialLabeling_OP extension of MaterialTrackingUnitAggregate.
/// </summary>
public sealed class MaterialTrackingUnitAggregateLabeling : MaterialTrackingUnitAggregateFacet, IMaterialTrackingUnitAggregateLabeling
{
    /// <inheritdoc />
    public string? LabelTemplate { get; set; }
}
