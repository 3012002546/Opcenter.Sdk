namespace Opcenter.Sdk.MasterData.Entitys.PICore_MS;

/// <summary>
/// Represents how the Material resources are stocked. It points to an Equipment Hierarchy Graph where you can
/// visualize how the Material resources are assigned to each Equipment in the graph.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class StorageHierarchy : Entity<StorageHierarchy>
{
    /// <summary>
    /// The natural key identifier of the Storage Hierarchy. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Storage Hierarchy.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Storage Hierarchy.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment Graph the Storage Hierarchy points to. Maximum length: 255
    /// </summary>
    public string? EquipmentGraphConfigurationNId { get; set; }
}
