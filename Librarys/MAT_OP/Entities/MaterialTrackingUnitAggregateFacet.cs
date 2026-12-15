using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// The common relationship between a MaterialTrackingUnitAggregate and its extensions.
/// </summary>
public interface IMaterialTrackingUnitAggregateFacet : IFacet
{
    /// <summary>
    /// The MaterialTrackingUnitAggregate owning the facet.
    /// </summary>
    MaterialTrackingUnitAggregate? MaterialTrackingUnitAggregate { get; }

    /// <summary>
    /// The identifier of the owning MaterialTrackingUnitAggregate.
    /// </summary>
    Guid? MaterialTrackingUnitAggregate_Id { get; }
}

/// <summary>
/// Base type for facets attached to a MaterialTrackingUnitAggregate.
/// </summary>
public class MaterialTrackingUnitAggregateFacet : Facet<MaterialTrackingUnitAggregate>, IMaterialTrackingUnitAggregateFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public MaterialTrackingUnitAggregate? MaterialTrackingUnitAggregate => Parent;

    /// <inheritdoc />
    public Guid? MaterialTrackingUnitAggregate_Id => ParentId;
}
