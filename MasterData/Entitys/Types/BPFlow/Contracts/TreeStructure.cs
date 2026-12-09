namespace Opcenter.Sdk.MasterData.Entitys.Types.BPFlow.Contracts;

/// <summary>
/// Contains User Task and User Activity details for tree structure view.
/// </summary>
public class TreeStructure
{
    /// <summary>
    /// The natural key identifier of the Process Definition Context User Field or Parameter. Maximum length:
    /// 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The natural key identifier of the Process Definition Context or Parameter direction. Maximum length:
    /// 255
    /// </summary>
    public string Parent { get; set; } = string.Empty;

    /// <summary>
    /// The type of information : Contexts or Parameters. Maximum length: 255
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Process Definition. Maximum length: 255
    /// </summary>
    public string ParentEntity { get; set; } = string.Empty;

    /// <summary>
    /// The type of the Process Definition Context User Field or Parameter. Maximum length: 255
    /// </summary>
    public string DataType { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the element for User Task or User Activity. Maximum length: 255
    /// </summary>
    public string? ElementNId { get; set; }

    /// <summary>
    /// Indicates if at runtime the value of the Context or Parameter can be modified or not.
    /// </summary>
    public bool IsReadOnly { get; set; }

    /// <summary>
    /// The natural key identifier of the Process Definition Context for User Task or User Activity context
    /// Maximum length: 255
    /// </summary>
    public string? Group { get; set; }
}
