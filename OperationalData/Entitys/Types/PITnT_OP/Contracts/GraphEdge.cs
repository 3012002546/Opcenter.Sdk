namespace Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

/// <summary>
/// Represents the GraphEdge value used by Opcenter.
/// </summary>
public class GraphEdge
{
    /// <summary>
    /// The Opcenter Id input field.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The Opcenter Name input field. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description input field. Maximum length: 255.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter SourceNodeId input field.
    /// </summary>
    public int SourceNodeId { get; set; }

    /// <summary>
    /// The Opcenter TargetNodeId input field.
    /// </summary>
    public int TargetNodeId { get; set; }

    /// <summary>
    /// The Opcenter Data input field.
    /// </summary>
    public GraphEdgeData? Data { get; set; }
}
