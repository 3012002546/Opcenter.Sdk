namespace Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;

/// <summary>
/// Defines an Equipment Graph Link Configuration, which is the configuration of the connection between two
/// Equipment Graph Nodes.
/// </summary>
public class EquipmentGraphLinkConfigurationParameterType
{
    /// <summary>
    /// The identifier of the Equipment Graph Node Configuration that is the source of the link. Maximum
    /// length: 255
    /// </summary>
    public string? SourceId { get; set; }

    /// <summary>
    /// The identifier of the Equipment Graph Node Configuration that is the destination of the link. Maximum
    /// length: 255
    /// </summary>
    public string? DestinationId { get; set; }

    /// <summary>
    /// Additional information on the Equipment Graph Link Configuration. Maximum length: 512.
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// The identifier of Equipment Graph Link Configuration. Maximum length: 255
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The starting point of the link, using the source node as reference. Possible values are: top, bottom,
    /// left, right. For example, TOP means that the link starts from the top of the node. Maximum length: 255
    /// </summary>
    public string? SourcePosition { get; set; }

    /// <summary>
    /// The ending point of the link, using the destination node as reference. Possible values are: top,
    /// bottom, left, right. For example, TOP means that the link ends at the top of the node. Maximum length:
    /// 255
    /// </summary>
    public string? DestinationPosition { get; set; }

    /// <summary>
    /// TRUE if the link must be deleted; FALSE otherwise.
    /// </summary>
    public bool? ToBeDeleted { get; set; }
}
