namespace Opcenter.Sdk.MasterData.Entitys.MAT_MS.Apps.UDM;

/// <summary>
/// Defines a specific Material.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class MAT_Material : Entity<MAT_Material>
{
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
    public bool IsCurrent { get; set; }

    /// <summary>
    /// The unique identifier of the Material. Maximum length: 384 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string UId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Material. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Material.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Material.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Unit of Measure associated to the Material. Maximum length: 255
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The natural key identifier of the related Material Template. Maximum length: 255
    /// </summary>
    public string? TemplateNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<MAT_MaterialGroup>? MaterialGroups { get; set; }

    /// <summary>
    /// The Opcenter Properties field.
    /// </summary>
    public List<MaterialProperty>? Properties { get; set; }
}
