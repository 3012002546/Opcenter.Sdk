namespace Opcenter.Sdk.OperationalData.Entitys.PICore_OP;

/// <summary>
/// Represents the Inspection Order and the Work Order to which it is associated.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class InspectionOrderToWorkOrder : Entity<InspectionOrderToWorkOrder>
{
    /// <summary>
    /// The natural identifier of the Inspection Order. Maximum length: 255
    /// </summary>
    public string? InspectionOrderNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public global::Opcenter.Sdk.OperationalData.Entitys.UDM_OP.Apps.PICore.WorkOrder? WorkOrder { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrder.
    /// </summary>
    public Guid? WorkOrder_Id { get; set; }
}
