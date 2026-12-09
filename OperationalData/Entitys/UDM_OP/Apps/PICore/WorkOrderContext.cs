namespace Opcenter.Sdk.OperationalData.Entitys.UDM_OP.Apps.PICore;

/// <summary>
/// Additional information added to a Task created through a Work Order.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkOrderContext : Entity<WorkOrderContext>
{
    /// <summary>
    /// The natural key identifier of the Work Order related to the Task. Maximum length: 255
    /// </summary>
    public string? WorkOrderNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Order Operation related to the Task. Maximum length: 255
    /// </summary>
    public string? WorkOrderOperationNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public global::Opcenter.Sdk.OperationalData.Entitys.TSK_OP.Apps.PICore.Task? Task { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Task.
    /// </summary>
    public Guid? Task_Id { get; set; }
}
