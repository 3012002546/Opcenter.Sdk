namespace Opcenter.Sdk.MasterData.Entitys.MAT_MS;

/// <summary>
/// Defines a group of Materials.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public class MaterialGroup : Entity<MaterialGroup>
{
    /// <summary>
    /// The natural key identifier of the Material Group.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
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
    /// The related Materials.
    /// </summary>
    public List<Material>? Materials { get; set; }

    /// <summary>
    /// The child Material Groups.
    /// </summary>
    public List<MaterialGroup>? MaterialGroupChildren { get; set; }
}
