namespace Opcenter.Sdk.OperationalData.Entitys.PIOrder_OP.Apps.PICore;

/// <summary>
/// Defines an Order Operation Equipment Requirement.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OrderOperationEquipmentRequirement : Entity<OrderOperationEquipmentRequirement>
{
    /// <summary>
    /// The natural identifier of the Equipment required for the order operation. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The natural identifier of the Group of Equipment required for the order operation. Maximum length: 255
    /// </summary>
    public string? EquipmentGroupNId { get; set; }

    /// <summary>
    /// Specifies the priority of the Equipment used when assigning it.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public OrderOperation? OrderOperation { get; set; }

    /// <summary>
    /// This field is used to indicate Requirements related to each other. Maximum length: Max
    /// </summary>
    public string? RequirementTag { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by OrderOperation.
    /// </summary>
    public Guid? OrderOperation_Id { get; set; }
}
