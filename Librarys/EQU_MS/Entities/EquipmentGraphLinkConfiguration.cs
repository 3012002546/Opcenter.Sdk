using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents the configuration of a Link, which is the connection between two nodes, in an Equipment Graph.
/// The nodes may represent either an Equipment or a Group of Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentGraphLinkConfiguration : Entity<EquipmentGraphLinkConfiguration>
{
    /// <summary>
    /// Represents the label of a Link of an Equipment Graph. Maximum length: 255
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// The origin of the Link.
    /// </summary>
    public EquipmentGraphNodeConfiguration? Source { get; set; }

    /// <summary>
    /// The destination of the Link.
    /// </summary>
    public EquipmentGraphNodeConfiguration? Destination { get; set; }

    /// <summary>
    /// The starting point of the link, using the source node as reference. Possible values are: top, bottom,
    /// left, right. For example, TOP means that the link starts from the top of the source node. Maximum
    /// length: 255
    /// </summary>
    public string? SourcePosition { get; set; }

    /// <summary>
    /// The ending point of the link, using the destination node as reference. Possible values are: top,
    /// bottom, left, right. For example, TOP means that the link ends at the top of the destination node.
    /// Maximum length: 255
    /// </summary>
    public string? DestinationPosition { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Source.
    /// </summary>
    public Guid? Source_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Destination.
    /// </summary>
    public Guid? Destination_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentGraphNodeConfiguration used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Source_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentGraphNodeConfiguration used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Destination_IsDeleted { get; set; }
}
