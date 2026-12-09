namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIMaterial_OP.Contracts;

/// <summary>
/// Represents the RequirementMTUWithSequence value used by Opcenter.
/// </summary>
public class RequirementMTUWithSequence
{
    /// <summary>
    /// The Opcenter MTUNId input field. Maximum length: 255.
    /// </summary>
    public string MTUNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Sequence input field.
    /// </summary>
    public int? Sequence { get; set; }
}
