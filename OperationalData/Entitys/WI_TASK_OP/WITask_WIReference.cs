using Opcenter.Sdk.OperationalData.Entitys.TSK_OP.Apps.WITask;

namespace Opcenter.Sdk.OperationalData.Entitys.WI_TASK_OP;

/// <summary>
/// Defines a Work Instruction during the runtime phase.
/// </summary>
[OpcenterApp(OpcenterApps.WITask)]
public class WITask_WIReference : Entity<WITask_WIReference>
{
    /// <summary>
    /// Relation between Task Instance and Work Instruction instance.
    /// </summary>
    public WITask_Task? Task { get; set; }

    /// <summary>
    /// The primary key identifier of the Work Instruction.
    /// </summary>
    public Guid WorkInstructionId { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Task.
    /// </summary>
    public Guid? Task_Id { get; set; }
}
