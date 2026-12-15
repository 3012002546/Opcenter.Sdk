using Opcenter.Sdk.Librarys.MAT_OP.Entities;

namespace Opcenter.Sdk.Librarys.MaterialLabeling_OP.Facets;

/// <summary>
/// The MaterialTrackingUnitAggregateTemplateLabeling facet published by MaterialLabeling_OP for
/// MaterialTrackingUnitAggregateTemplate.
/// </summary>
public interface IMaterialTrackingUnitAggregateTemplateLabeling : IMaterialTrackingUnitAggregateTemplateFacet
{
    /// <summary>
    /// The Label NId to use to print a MTU Aggregate Template Label. Maximum length: 255
    /// </summary>
    string? LabelTemplate { get; }
}

/// <summary>
/// The MaterialLabeling_OP extension of MaterialTrackingUnitAggregateTemplate.
/// </summary>
public sealed class MaterialTrackingUnitAggregateTemplateLabeling : MaterialTrackingUnitAggregateTemplateFacet, IMaterialTrackingUnitAggregateTemplateLabeling
{
    /// <inheritdoc />
    public string? LabelTemplate { get; set; }
}
