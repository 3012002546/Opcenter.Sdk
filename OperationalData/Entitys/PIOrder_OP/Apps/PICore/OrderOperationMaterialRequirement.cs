namespace Opcenter.Sdk.OperationalData.Entitys.PIOrder_OP.Apps.PICore;

/// <summary>
/// Defines an Order Operation Material Requirement.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OrderOperationMaterialRequirement : Entity<OrderOperationMaterialRequirement>
{
    /// <summary>
    /// The natural identifier of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the existing Material.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of Material.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// Specifies the priority of the Material used when assigning it.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// You can use this property to classify Material depending on how it is used during the execution of a
    /// Work Order Operation, for example as consumed or produced. No predefined values are provided. Maximum
    /// length: 255
    /// </summary>
    public string? Usage { get; set; }

    /// <summary>
    /// Specifies how the Material will be used during the execution of a Work Order Operation. For example,
    /// the Material could represent either the contribution or the result of the Work Order Operation. The
    /// pre-defined values that can be assigned to this property are: INPUT and OUTPUT. Maximum length: 255
    /// </summary>
    public string? Direction { get; set; }

    /// <summary>
    /// TRUE if the quantity assigned to the material specification can not be scaled. FALSE otherwise.
    /// </summary>
    public bool? FixedQuantity { get; set; }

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
