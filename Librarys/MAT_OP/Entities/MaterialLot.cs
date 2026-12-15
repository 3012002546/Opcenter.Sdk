using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.MAT_OP.Entities;

/// <summary>
/// Defines a Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialLot : Entity<MaterialLot>
{
    private List<MaterialLotFacet>? _facets;

    /// <summary>
    /// The name assigned to the Material Lot.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Material Lot.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The status of the Material Lot.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Lot. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Material related to the Material Lot. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material related to the Material Lot (if null = Current).
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The unique identifier of the Material related to the Material Lot. Maximum length: 384
    /// </summary>
    public string? MaterialUId { get; set; }

    /// <summary>
    /// The natural key identifier of the Material Lot Template used to create the Material Lot. The Default
    /// template is used whenever a template is not specified. Maximum length: 255
    /// </summary>
    public string? TemplateNId { get; set; }

    /// <summary>
    /// The quantity of the Material Lot.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The Opcenter MaterialTrackingUnits field.
    /// </summary>
    [PublishedIn(OpcenterApps.Material, OpcenterApps.PICore, OpcenterApps.Sampling)]
    public List<MaterialTrackingUnit>? MaterialTrackingUnits { get; set; }

    /// <summary>
    /// The Opcenter Properties field.
    /// </summary>
    [PublishedIn(OpcenterApps.Material)]
    public List<MaterialLotProperty>? Properties { get; set; }

    /// <summary>
    /// The facets loaded for this MaterialLot. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.Material, OpcenterApps.MaterialIssuing, OpcenterApps.PICore, OpcenterApps.Sampling)]
    public List<MaterialLotFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<MaterialLot>.Attach(this, value);
    }
}
