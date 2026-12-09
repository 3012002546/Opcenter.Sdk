namespace Opcenter.Sdk.MasterData.Entitys.Types.WorkInstruction.Contracts;

/// <summary>
/// Represents the Section NId, Step NId, and Step Item NId of the Work Instruction Definition.
/// </summary>
public class WorkInstructionDefinitionContentType
{
    /// <summary>
    /// The natural key identifier of the Work Instruction Definition Section. Maximum length: 255
    /// </summary>
    public string SectionNId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Work Instruction Definition Step. Maximum length: 255
    /// </summary>
    public string StepNId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Work Instruction Definition Step Item. Maximum length: 255
    /// </summary>
    public string StepItemNId { get; set; } = string.Empty;
}
