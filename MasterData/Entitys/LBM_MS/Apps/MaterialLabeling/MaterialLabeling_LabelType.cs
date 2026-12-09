namespace Opcenter.Sdk.MasterData.Entitys.LBM_MS.Apps.MaterialLabeling;

/// <summary>
/// Defines a Label Type.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialLabeling)]
public class MaterialLabeling_LabelType : Entity<MaterialLabeling_LabelType>
{
    /// <summary>
    /// The natural key identifier of the Label Type. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Additional information on the Label Type.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The name assigned to the Label Type.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter LabelTemplates field.
    /// </summary>
    public List<MaterialLabeling_LabelTemplate>? LabelTemplates { get; set; }

    /// <summary>
    /// The Opcenter LabelTags field.
    /// </summary>
    public List<MaterialLabeling_LabelTag>? LabelTags { get; set; }
}
