namespace Opcenter.Sdk.MasterData.Entitys.MAT_MS.Apps.DefectMaterial;

/// <summary>
/// Defines a group of Materials.
/// </summary>
[OpcenterApp(OpcenterApps.DefectMaterial)]
public class DefectMaterial_MaterialGroup : Entity<DefectMaterial_MaterialGroup>
{
    /// <summary>
    /// The natural key identifier of the Material Group. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Material Group.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Material Group.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<DefectMaterial_MaterialGroup>? MaterialGroupParents { get; set; }

    /// <summary>
    /// The Opcenter MaterialGroupChildren field.
    /// </summary>
    public List<DefectMaterial_MaterialGroup>? MaterialGroupChildren { get; set; }

    /// <summary>
    /// The Opcenter Materials field.
    /// </summary>
    public List<DefectMaterial_Material>? Materials { get; set; }
}
