namespace Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

/// <summary>
/// Represents the GraphEdgeData value used by Opcenter.
/// </summary>
public class GraphEdgeData
{
    /// <summary>
    /// The Opcenter OperationId input field.
    /// </summary>
    public Guid OperationId { get; set; }

    /// <summary>
    /// The Opcenter TimeStamp input field.
    /// </summary>
    public DateTimeOffset? TimeStamp { get; set; }

    /// <summary>
    /// The Opcenter RelativeQuantityContribution input field.
    /// </summary>
    public decimal? RelativeQuantityContribution { get; set; }

    /// <summary>
    /// The Opcenter SourceQuantity input field.
    /// </summary>
    public decimal? SourceQuantity { get; set; }

    /// <summary>
    /// The Opcenter SourceUoMNId input field. Maximum length: 255.
    /// </summary>
    public string? SourceUoMNId { get; set; }

    /// <summary>
    /// The Opcenter TargetQuantity input field.
    /// </summary>
    public decimal? TargetQuantity { get; set; }

    /// <summary>
    /// The Opcenter TargetUoMNId input field. Maximum length: 255.
    /// </summary>
    public string? TargetUoMNId { get; set; }

    /// <summary>
    /// The Opcenter GraphEdges input field.
    /// </summary>
    public List<GraphEdge>? GraphEdges { get; set; }

    /// <summary>
    /// The Opcenter LotNId input field. Maximum length: 255.
    /// </summary>
    public string? LotNId { get; set; }
}
