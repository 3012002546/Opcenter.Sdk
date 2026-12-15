using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// Creates a Material Tracking Unit Aggregate Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialTrackingUnitAggregateTemplate : Entity<MaterialTrackingUnitAggregateTemplate>
{
    private List<MaterialTrackingUnitAggregateTemplateFacet>? _facets;

    /// <summary>
    /// The natural key identifier of the Material Tracking Unit Aggregate Template. Maximum length: 255 Part
    /// of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Material Tracking Unit Aggregate Template.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Material Tracking Unit Aggregate Template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the State Machine, on which the Initial Status, assigned to the entity
    /// created by the template, is based. Maximum length: 255
    /// </summary>
    public string? StateMachineNId { get; set; }

    /// <summary>
    /// Indicates if the Template is set as Default. The Default template is used whenever a template is not
    /// specified. Default: false
    /// </summary>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// The Opcenter Properties field.
    /// </summary>
    public List<MaterialTrackingUnitAggregateTemplateProperty>? Properties { get; set; }

    /// <summary>
    /// The facets loaded for this MaterialTrackingUnitAggregateTemplate. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.Material)]
    public List<MaterialTrackingUnitAggregateTemplateFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<MaterialTrackingUnitAggregateTemplate>.Attach(this, value);
    }
}
