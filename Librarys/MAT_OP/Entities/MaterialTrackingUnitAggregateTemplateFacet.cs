using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// The common relationship between a MaterialTrackingUnitAggregateTemplate and its extensions.
/// </summary>
public interface IMaterialTrackingUnitAggregateTemplateFacet : IFacet
{
    /// <summary>
    /// The MaterialTrackingUnitAggregateTemplate owning the facet.
    /// </summary>
    MaterialTrackingUnitAggregateTemplate? MaterialTrackingUnitAggregateTemplate { get; }

    /// <summary>
    /// The identifier of the owning MaterialTrackingUnitAggregateTemplate.
    /// </summary>
    Guid? MaterialTrackingUnitAggregateTemplate_Id { get; }
}

/// <summary>
/// Base type for facets attached to a MaterialTrackingUnitAggregateTemplate.
/// </summary>
public class MaterialTrackingUnitAggregateTemplateFacet : Facet<MaterialTrackingUnitAggregateTemplate>, IMaterialTrackingUnitAggregateTemplateFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public MaterialTrackingUnitAggregateTemplate? MaterialTrackingUnitAggregateTemplate => Parent;

    /// <inheritdoc />
    public Guid? MaterialTrackingUnitAggregateTemplate_Id => ParentId;
}
