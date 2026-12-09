namespace Opcenter.Sdk.MasterData.Entitys.WI_MS;

/// <summary>
/// This is a template to create a Work Instruction Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WorkInstructionTemplate : Entity<WorkInstructionTemplate>
{
    /// <summary>
    /// The natural key identifier of the Work Instruction Template. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Work Instruction Template.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Instruction Template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the Work Instruction Template is system defined.
    /// </summary>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// Indicates if the Work Instruction Template is set as default.
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// The Opcenter WorkInstructionTemplateParameters field.
    /// </summary>
    public List<WorkInstructionTemplateParameter>? WorkInstructionTemplateParameters { get; set; }
}
