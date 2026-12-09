using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Reading;

namespace Opcenter.Sdk.OperationalData.Entitys.WI_OP;

/// <summary>
/// A runtime Work Instruction instance.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WorkInstruction : Entity<WorkInstruction>
{
    /// <summary>
    /// The natural key identifier of the Work Instruction. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Work Instruction.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Instruction.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Instruction Definition. Maximum length: 255
    /// </summary>
    public string? WorkInstructionDefinitionNId { get; set; }

    /// <summary>
    /// The revision of the Work Instruction Definition. Maximum length: 255
    /// </summary>
    public string? WorkInstructionDefinitionRevision { get; set; }

    /// <summary>
    /// The detailed content of the Work Instruction.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Reading.WorkInstructionDesignValueType_Siemens_SimaticIT_MasterData_WI_MS_MSModel_Types? Design { get; set; }

    /// <summary>
    /// Indicates the current status of the Work Instruction. (Created, InEditing, Completed)
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// Denotes whether containing Work Instruction Steps can be re edited or not. Default: false
    /// </summary>
    public bool? IsReEditEnabled { get; set; }

    /// <summary>
    /// The Opcenter Parameters field.
    /// </summary>
    public List<WorkInstructionParameter>? Parameters { get; set; }

    /// <summary>
    /// The Opcenter Sections field.
    /// </summary>
    public List<WorkInstructionSection>? Sections { get; set; }
}
