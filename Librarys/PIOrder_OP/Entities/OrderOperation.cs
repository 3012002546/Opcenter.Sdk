namespace Opcenter.Sdk.Librarys.PIOrder_OP.Entities;

/// <summary>
/// Defines an Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public class OrderOperation : Entity<OrderOperation>
{
    /// <summary>
    /// The natural key identifier of the Order Operation. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of an MES existing Operation. Maximum length: 255
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The revision of the MES existing Operation.
    /// </summary>
    public string? OperationRevision { get; set; }

    /// <summary>
    /// Additional information on the Order Operation. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Specifies in what order the Operation is assigned to the Order.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// TRUE if you want the Work Order Operation, which is the runtime instance of the Order Operation, to
    /// take part in an automatic mechanism for status propagation in the context of the Work Order. FALSE
    /// otherwise.
    /// </summary>
    public bool? ExecutionPropagation { get; set; }

    /// <summary>
    /// TRUE if you want the Operation Specifications, linked to the Order, to be available at runtime in
    /// order to be used as Requirements of a Work Order Operation. FALSE otherwise.
    /// </summary>
    public bool? AvailableForWorkOrderEnrichment { get; set; }

    /// <summary>
    /// The Order the Operation is assigned to.
    /// </summary>
    public Order? Order { get; set; }

    /// <summary>
    /// The Opcenter OrderOperationParameterRequirements field.
    /// </summary>
    [PublishedIn(OpcenterApps.PIOrder)]
    public List<OrderOperationParameterRequirement>? OrderOperationParameterRequirements { get; set; }

    /// <summary>
    /// The Opcenter OrderOperationMaterialRequirements field.
    /// </summary>
    public List<OrderOperationMaterialRequirement>? OrderOperationMaterialRequirements { get; set; }

    /// <summary>
    /// The Opcenter OrderOperationEquipmentRequirements field.
    /// </summary>
    public List<OrderOperationEquipmentRequirement>? OrderOperationEquipmentRequirements { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Order.
    /// </summary>
    public Guid? Order_Id { get; set; }
}
