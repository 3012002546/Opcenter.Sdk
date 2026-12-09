using Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.WI_MS;

/// <summary>
/// It provides Work Instruction Definition capabilties
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WorkInstructionDefinition : Entity<WorkInstructionDefinition>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Instruction Definition. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Work Instruction Definition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Instruction Definition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The detailed content of the Work Instruction to be saved in JSON format.
    /// </summary>
    public WorkInstructionDesignValueType_Siemens_SimaticIT_MasterData_WI_MS_MSModel_Types? Design { get; set; }

    /// <summary>
    /// Indicates that the Work Instruction Definition is ready for execution.
    /// </summary>
    public bool? IsExecutable { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Instruction Template on which the Work Instruction Definition
    /// is based. Maximum length: 255
    /// </summary>
    public string? WorkInstructionTemplateNId { get; set; }

    /// <summary>
    /// The Opcenter Parameters field.
    /// </summary>
    public List<WorkInstructionDefinitionParameter>? Parameters { get; set; }
}
