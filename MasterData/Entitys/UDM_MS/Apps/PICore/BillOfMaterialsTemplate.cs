namespace Opcenter.Sdk.MasterData.Entitys.UDM_MS.Apps.PICore;

/// <summary>
/// Defines a Bill of Materials Template (see Master Data Template entity for details).
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class BillOfMaterialsTemplate : Entity<BillOfMaterialsTemplate>
{
    /// <summary>
    /// The Opcenter Name field.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description field.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter NId field.
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The Opcenter IsDefault field.
    /// </summary>
    public bool? IsDefault { get; set; }
}
