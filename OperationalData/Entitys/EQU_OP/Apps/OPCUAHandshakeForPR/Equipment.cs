using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Reading;

namespace Opcenter.Sdk.OperationalData.Entitys.EQU_OP.Apps.OPCUAHandshakeForPR;

/// <summary>
/// Represents the Equipment in the runtime environment.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public class Equipment : Entity<Equipment>
{
    /// <summary>
    /// The natural key identifier of the Equipment. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Equipment.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Equipment.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Calendar. Maximum length: 255
    /// </summary>
    public string? WorkCalendarNId { get; set; }

    /// <summary>
    /// The status of the Equipment.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// The primary key identifier of the Equipment Configuration.
    /// </summary>
    public Guid? EquipmentConfigurationId { get; set; }

    /// <summary>
    /// The categorization value to be assigned to Equipment Level. Maximum length: 255
    /// </summary>
    public string? LevelNId { get; set; }
}
