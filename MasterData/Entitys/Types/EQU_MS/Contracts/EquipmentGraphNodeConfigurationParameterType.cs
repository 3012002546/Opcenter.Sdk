namespace Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;

/// <summary>
/// Defines an Equipment Graph Node Configuration, which is the representation in the graph of an Equipment
/// Configuration or an Equipment Group Configuration.
/// </summary>
public class EquipmentGraphNodeConfigurationParameterType
{
    /// <summary>
    /// The identifier of the Equipment Graph Node Configuration. Maximum length: 255
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The natural identifier of the Equipment Configuration. Maximum length: 255
    /// </summary>
    public string? EquipmentConfigurationNId { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment Group Configuration. Maximum length: 255
    /// </summary>
    public string? EquipmentGroupConfigurationNId { get; set; }

    /// <summary>
    /// The x-coordinate in the graph.
    /// </summary>
    public int? OffsetX { get; set; }

    /// <summary>
    /// The y-coordinate in the graph.
    /// </summary>
    public int? OffsetY { get; set; }

    /// <summary>
    /// TRUE if the node must be deleted; FALSE otherwise.
    /// </summary>
    public bool? ToBeDeleted { get; set; }
}
