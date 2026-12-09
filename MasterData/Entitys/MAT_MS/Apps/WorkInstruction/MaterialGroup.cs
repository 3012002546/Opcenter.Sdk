namespace Opcenter.Sdk.MasterData.Entitys.MAT_MS.Apps.WorkInstruction;

/// <summary>
/// Defines a group of Materials.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class MaterialGroup : Entity<MaterialGroup>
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
    public List<MaterialGroup>? MaterialGroupParents { get; set; }

    /// <summary>
    /// The Opcenter MaterialGroupChildren field.
    /// </summary>
    public List<MaterialGroup>? MaterialGroupChildren { get; set; }

    /// <summary>
    /// The Opcenter Materials field.
    /// </summary>
    public List<Material>? Materials { get; set; }
}
