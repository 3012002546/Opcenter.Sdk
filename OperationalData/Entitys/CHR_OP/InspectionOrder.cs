using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Reading;

namespace Opcenter.Sdk.OperationalData.Entitys.CHR_OP;

/// <summary>
/// Contains the attributes of Inspection Orders created from Bill of Quality.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class InspectionOrder : Entity<InspectionOrder>
{
    /// <summary>
    /// Natural Identifier of Inspection Order. Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// Name of Inspection Order.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Description of the Inspection Order. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The NId of the Inspection Master Plan from which the Inspection Order is created. Maximum length: 255
    /// </summary>
    public string? BillOfQualityNId { get; set; }

    /// <summary>
    /// The revision of the Inspection Master Plan from which the Inspection Order is created . Maximum
    /// length: 255
    /// </summary>
    public string? BillOfQualityRevision { get; set; }

    /// <summary>
    /// Status of Inspection Order.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// The Material of the MTU associated to the Inspection Order. Maximum length: 255
    /// </summary>
    public string? MTUMaterial { get; set; }

    /// <summary>
    /// The code of the MTU associated to the Inspection Order. Maximum length: 255
    /// </summary>
    public string? MTUCode { get; set; }

    /// <summary>
    /// The Opcenter InspectionOrderOperations field.
    /// </summary>
    public List<InspectionOrderOperation>? InspectionOrderOperations { get; set; }
}
