namespace Opcenter.Sdk.OperationalData.Entitys.ProcessHistorian_OP;

/// <summary>
/// Represents the history of the context sent to Historian when an equipment is allocated or released.
/// </summary>
[OpcenterApp(OpcenterApps.ProcessHistorian)]
public class HistorianContextHistory : Entity<HistorianContextHistory>
{
    /// <summary>
    /// The natural identifier of the Work Order. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string WorkOrderNId { get; set; } = string.Empty;

    /// <summary>
    /// The natural identifier of the Work Order Operation. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string WorkOrderOperationNId { get; set; } = string.Empty;

    /// <summary>
    /// The natural identifier of the Equipment. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string EquipmentNId { get; set; } = string.Empty;

    /// <summary>
    /// The natural identifier of the Equipment in the Historian enviroment. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string HistorianId { get; set; } = string.Empty;

    /// <summary>
    /// The type of sending.
    /// </summary>
    public global::Opcenter.Sdk.OperationalData.Entitys.Types.ProcessHistorian_OP.Reading.SendingTypeEnum SendingType { get; set; }

    /// <summary>
    /// The system time at which the context is set or unset on Historian. Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }
}
