using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.MAT_MS.Entities;

/// <summary>
/// Defines a specific Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class Material : Entity<Material>
{
    private List<MaterialFacet>? _facets;

    /// <summary>
    /// The unique identifier of the Material.
    /// </summary>
    /// <remarks>
    /// Maximum length is 384.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string UId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Material.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The revision of the Material.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The revision of the source Material.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// Indicates whether this Material is the current revision.
    /// </summary>
    public bool? IsCurrent { get; set; }

    /// <summary>
    /// The name assigned to the Material.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Material.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure associated to the Material.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The natural key identifier of the related Material Template.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? TemplateNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<MaterialGroup>? MaterialGroups { get; set; }

    /// <summary>
    /// The related Material Properties.
    /// </summary>
    [PublishedIn(OpcenterApps.Material, OpcenterApps.UDM)]
    public List<MaterialProperty>? Properties { get; set; }

    /// <summary>
    /// The facets loaded for this Material. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.Material, OpcenterApps.PICore, OpcenterApps.PIOrder, OpcenterApps.UDM, OpcenterApps.WorkInstruction)]
    public List<MaterialFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<Material>.Attach(this, value);
    }
}
