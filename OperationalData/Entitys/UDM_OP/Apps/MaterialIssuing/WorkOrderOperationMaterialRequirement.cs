namespace Opcenter.Sdk.OperationalData.Entitys.UDM_OP.Apps.MaterialIssuing;

/// <summary>
/// Defines a Work Order Operation Material Requirement.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public class WorkOrderOperationMaterialRequirement : Entity<WorkOrderOperationMaterialRequirement>
{
    /// <summary>
    /// The natural key identifier of the Material Group related to the Work Order Operation Material
    /// Requirement. Maximum length: 255
    /// </summary>
    public string? MaterialGroupNId { get; set; }

    /// <summary>
    /// The natural key identifier of the Material related to the Work Order Operation Material Requirement.
    /// Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Work Order Operation Material Requirement.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of the Work Order Operation Material Requirement.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The sequence number of the Work Order Operation Material Requirement.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkOrderOperation? WorkOrderOperation { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperation.
    /// </summary>
    public Guid? WorkOrderOperation_Id { get; set; }
}
