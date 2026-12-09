namespace Opcenter.Sdk.OperationalData.Entitys.EQU_OP.Apps.PICore;

/// <summary>
/// Represents a Node of an Equipment Graph. The node may represent an Equipment or an Equipment Group.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class EquipmentGraphNode : Entity<EquipmentGraphNode>
{
    /// <summary>
    /// The natural identifier of the Equipment Graph Configuration. Maximum length: 255
    /// </summary>
    public string? EquipmentGraphConfigurationNId { get; set; }

    /// <summary>
    /// The type of the Equipment Graph Maximum length: 255
    /// </summary>
    public string? EquipmentGraphType { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment Group. Maximum length: 255
    /// </summary>
    public string? EquipmentGroupNId { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The primary key identifier of the Equipment Graph Node Configuration.
    /// </summary>
    public Guid EquipmentGraphNodeConfigurationId { get; set; }

    /// <summary>
    /// The x-coordinate in the graph. Default: 0
    /// </summary>
    public int OffsetX { get; set; }

    /// <summary>
    /// The y-coordinate in the graph. Default: 0
    /// </summary>
    public int OffsetY { get; set; }
}
