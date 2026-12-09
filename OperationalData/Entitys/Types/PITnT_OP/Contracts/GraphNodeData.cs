namespace Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

/// <summary>
/// Represents the GraphNodeData value used by Opcenter.
/// </summary>
public class GraphNodeData
{
    /// <summary>
    /// The Opcenter MTUNId input field. Maximum length: 255.
    /// </summary>
    public string? MTUNId { get; set; }

    /// <summary>
    /// The Opcenter MTUId input field.
    /// </summary>
    public Guid? MTUId { get; set; }

    /// <summary>
    /// The Opcenter LotNId input field. Maximum length: 255.
    /// </summary>
    public string? LotNId { get; set; }
}
