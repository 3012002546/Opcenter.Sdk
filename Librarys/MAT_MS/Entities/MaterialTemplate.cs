namespace Opcenter.Sdk.Librarys.MAT_MS.Entities;

/// <summary>
/// Defines the template for the Material Definition.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialTemplate : Entity<MaterialTemplate>
{
    /// <summary>
    /// The natural key identifier of the Material Template.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Material Template.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Material Template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the Material Template is set as default.
    /// The Default template is used whenever a template is not specified.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// The natural key identifier of the related Unit of Measure.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The related Material Template Properties.
    /// </summary>
    [PublishedIn(OpcenterApps.Material, OpcenterApps.UDM)]
    public List<MaterialTemplateProperty>? Properties { get; set; }
}
