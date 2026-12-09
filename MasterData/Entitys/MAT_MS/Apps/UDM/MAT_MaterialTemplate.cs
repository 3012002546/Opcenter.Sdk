namespace Opcenter.Sdk.MasterData.Entitys.MAT_MS.Apps.UDM;

/// <summary>
/// Defines the template for the Material Definition.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class MAT_MaterialTemplate : Entity<MAT_MaterialTemplate>
{
    /// <summary>
    /// The natural key identifier of the Material Template. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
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
    /// The natural key identifier of the related Unit of Measure. Maximum length: 255
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// Indicates if the Material Template is set as default. The Default template is used whenever a template
    /// is not specified. Default: false
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// The Opcenter Properties field.
    /// </summary>
    public List<MaterialTemplateProperty>? Properties { get; set; }
}
