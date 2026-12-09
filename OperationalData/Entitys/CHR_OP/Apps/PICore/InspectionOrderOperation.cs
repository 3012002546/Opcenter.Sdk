namespace Opcenter.Sdk.OperationalData.Entitys.CHR_OP.Apps.PICore;

/// <summary>
/// Represents the information on the Inspection Order Operation associated with the Inspection Order.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class InspectionOrderOperation : Entity<InspectionOrderOperation>
{
    /// <summary>
    /// Natural Identifier of Inspection Order Operation. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// Name of Inspection Order Operation. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Description of Inspection Order Operation. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Sequence of Inspection Order Operation.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Natural Identifier of Runtime Container. Maximum length: 255
    /// </summary>
    public string? RuntimeCharacteristicRepresentationContainerNId { get; set; }

    /// <summary>
    /// Natural Identifier of Inspection Operation. Maximum length: 255
    /// </summary>
    public string? InspectionOperationNId { get; set; }

    /// <summary>
    /// Revision of Inspection Operation. Maximum length: 255
    /// </summary>
    public string? InspectionOperationRevision { get; set; }

    /// <summary>
    /// The NId of the Equipment associated to the Inspection Order Operation. Maximum length: 255
    /// </summary>
    public string? ManufacturingEquipmentNId { get; set; }

    /// <summary>
    /// Natural Identifier of Material associated with Inspection Order Operation. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// Revision of Material associated with Inspection Order Operation. Maximum length: 255
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// For Every InspectionOrder we can have any number of InspectionOrderOperation
    /// </summary>
    public InspectionOrder? InspectionOrder { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by InspectionOrder.
    /// </summary>
    public Guid? InspectionOrder_Id { get; set; }
}
