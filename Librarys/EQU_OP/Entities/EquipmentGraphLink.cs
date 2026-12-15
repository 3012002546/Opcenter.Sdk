using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.EQU_OP.Entities;

/// <summary>
/// Represents a Link in an Equipment Graph, that is the connection between two graph Nodes.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentGraphLink : Entity<EquipmentGraphLink>
{
    /// <summary>
    /// The label of the edge Maximum length: 255
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// The origin of the Link.
    /// </summary>
    public EquipmentGraphNode? Source { get; set; }

    /// <summary>
    /// The destination of the Link.
    /// </summary>
    public EquipmentGraphNode? Destination { get; set; }

    /// <summary>
    /// The starting point of the link, using the source node as reference. Possible values are: top, bottom,
    /// left, right. For example, top means that the link starts from the top of the node. Maximum length: 255
    /// </summary>
    public string? SourcePosition { get; set; }

    /// <summary>
    /// The ending point of the link, using the destination node as reference. Possible values are: top,
    /// bottom, left, right. For example, top means that the link ends at the top of the node. Maximum length:
    /// 255
    /// </summary>
    public string? DestinationPosition { get; set; }

    /// <summary>
    /// The primary key identifier of the Equipment Graph Link Configuration.
    /// </summary>
    public Guid? EquipmentGraphLinkConfigurationId { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Source.
    /// </summary>
    public Guid? Source_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Destination.
    /// </summary>
    public Guid? Destination_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentGraphNode used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Source_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentGraphNode used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Destination_IsDeleted { get; set; }
}
