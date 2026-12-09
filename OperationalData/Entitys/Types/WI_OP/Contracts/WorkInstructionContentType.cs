namespace Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

/// <summary>
/// Represents the WorkInstructionContentType value used by Opcenter.
/// </summary>
public class WorkInstructionContentType
{
    /// <summary>
    /// The Opcenter SectionNId input field. Maximum length: 255.
    /// </summary>
    public string SectionNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter StepNId input field. Maximum length: 255.
    /// </summary>
    public string StepNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter StepItem input field.
    /// </summary>
    public StepItemType? StepItem { get; set; }
}
