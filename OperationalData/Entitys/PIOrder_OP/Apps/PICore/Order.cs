using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Reading;

namespace Opcenter.Sdk.OperationalData.Entitys.PIOrder_OP.Apps.PICore;

/// <summary>
/// Represents a production request coming from an external business process management system.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class Order : Entity<Order>
{
    /// <summary>
    /// The actual end time of the Order.
    /// </summary>
    public DateTimeOffset? ActualEndTime { get; set; }

    /// <summary>
    /// The actual start time of the Order.
    /// </summary>
    public DateTimeOffset? ActualStartTime { get; set; }

    /// <summary>
    /// Additional information on the Order.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The natural identifier of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The revision of the Material. An empty field implies the usage of the current revision.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The name assigned to the Order.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The natural key identifier of the Order. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The planned end time of the Order.
    /// </summary>
    public DateTimeOffset? PlannedEndTime { get; set; }

    /// <summary>
    /// The planned start time of the Order.
    /// </summary>
    public DateTimeOffset? PlannedStartTime { get; set; }

    /// <summary>
    /// The quantity of Material.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The status of the Order.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// Type of activity. Maximum length: 255
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    public List<OrderUserField>? UserFields { get; set; }

    /// <summary>
    /// The Opcenter Operations field.
    /// </summary>
    public List<OrderOperation>? Operations { get; set; }
}
