using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents the configuration of a Node in an Equipment Graph. The node may represent either an Equipment
/// or a group of Equipment. If you give a value to both EquipmentConfigurationNId and
/// EquipmentGroupConfigurationNId, the Equipment Configuration you specify must belong to the specified
/// Equipment Group Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentGraphNodeConfiguration : Entity<EquipmentGraphNodeConfiguration>
{
    /// <summary>
    /// The natural identifier of the Equipment Configuration. Maximum length: 255
    /// </summary>
    public string? EquipmentConfigurationNId { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment Group Configuration. Maximum length: 255
    /// </summary>
    public string? EquipmentGroupConfigurationNId { get; set; }

    /// <summary>
    /// The Equipment Graph Configuration to which the node belongs.
    /// </summary>
    public EquipmentGraphConfiguration? EquipmentGraphConfiguration { get; set; }

    /// <summary>
    /// The x-coordinate in the graph. Default: 0
    /// </summary>
    public int? OffsetX { get; set; }

    /// <summary>
    /// The y-coordinate in the graph. Default: 0
    /// </summary>
    public int? OffsetY { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by EquipmentGraphConfiguration.
    /// </summary>
    public Guid? EquipmentGraphConfiguration_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentGraphConfiguration used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? EquipmentGraphConfiguration_IsDeleted { get; set; }
}
