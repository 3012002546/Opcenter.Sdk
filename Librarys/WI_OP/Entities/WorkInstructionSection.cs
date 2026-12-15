using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.WI_OP.Entities;

/// <summary>
/// Defines a Section of a Work Instruction at runtime.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WorkInstructionSection : Entity<WorkInstructionSection>
{
    /// <summary>
    /// The natural key identifier of the Work Instruction Section. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The title of the Work Instruction Section. Maximum length: 255
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Indicates the name of the user who completes the Work Instruction Section. Maximum length: 255
    /// </summary>
    public string? CompletedBy { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkInstruction? WorkInstruction { get; set; }

    /// <summary>
    /// A progression of integral numbers of the Work Instruction Section.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Flag indicating whether the Work Instruction Section has been completed (True) or not (False).
    /// Default: false
    /// </summary>
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// The Opcenter Steps field.
    /// </summary>
    public List<WorkInstructionStep>? Steps { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkInstruction.
    /// </summary>
    public Guid? WorkInstruction_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkInstruction used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkInstruction_IsDeleted { get; set; }
}
