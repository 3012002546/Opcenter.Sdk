using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.WI_TASK_OP.Entities;

/// <summary>
/// Defines a Work Instruction during the runtime phase.
/// </summary>
[OpcenterApp(OpcenterApps.WITask)]
public class WITask_WIReference : Entity<WITask_WIReference>
{
    /// <summary>
    /// Relation between Task Instance and Work Instruction instance.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.TSK_OP.Entities.Task? Task { get; set; }

    /// <summary>
    /// The primary key identifier of the Work Instruction.
    /// </summary>
    public Guid WorkInstructionId { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Task.
    /// </summary>
    public Guid? Task_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Task used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Task_IsDeleted { get; set; }
}
