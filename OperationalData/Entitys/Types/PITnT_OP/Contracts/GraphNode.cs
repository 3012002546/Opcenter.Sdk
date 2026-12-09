namespace Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

/// <summary>
/// Represents the GraphNode value used by Opcenter.
/// </summary>
public class GraphNode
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
    /// The Opcenter Data input field.
    /// </summary>
    public GraphNodeData? Data { get; set; }
}
