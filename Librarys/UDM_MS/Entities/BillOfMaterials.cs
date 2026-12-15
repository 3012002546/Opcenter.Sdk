using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.UDM_MS.Entities;

/// <summary>
/// Defines a Bill of Materials.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class BillOfMaterials : Entity<BillOfMaterials>
{
    private List<BillOfMaterialsFacet>? _facets;

    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool? IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Bill of Materials. Part of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Bill of Materials.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Addition information on the Bill of Materials.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The reference quantity of the Bill of Materials.
    /// </summary>
    public QuantityType? ReferenceQuantity { get; set; }

    /// <summary>
    /// The natural key identifier of the Bill of Materials template. The Default template is used whenever a
    /// template is not specified. Maximum length: Max
    /// </summary>
    public string? TemplateNId { get; set; }

    /// <summary>
    /// The Opcenter BillOfMaterialsItems field.
    /// </summary>
    public List<BillOfMaterialsItem>? BillOfMaterialsItems { get; set; }

    /// <summary>
    /// The Opcenter BillOfMaterialsUserFields field.
    /// </summary>
    [PublishedIn(OpcenterApps.UDM)]
    public List<BillOfMaterialsUserField>? BillOfMaterialsUserFields { get; set; }

    /// <summary>
    /// The facets loaded for this BillOfMaterials. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.PICore, OpcenterApps.UDM)]
    public List<BillOfMaterialsFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<BillOfMaterials>.Attach(this, value);
    }
}
