namespace Opcenter.Sdk.OperationalData.Entitys.OPCUAConnect_OP.Apps.OPCUAHandshakeForPR;

/// <summary>
/// Represents the binding between a piece of Equipment and an Automation Node.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public class EquipmentToAutomationNode : Entity<EquipmentToAutomationNode>
{
    /// <summary>
    /// The Equipment entity to which the Automation Node is bound.
    /// </summary>
    public global::Opcenter.Sdk.OperationalData.Entitys.EQU_OP.Apps.OPCUAHandshakeForPR.Equipment? Equipment { get; set; }

    /// <summary>
    /// The natural identifier of the Automation Node that is bound to the piece of Equipment. Maximum length:
    /// 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string AutomationNodeNId { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by Equipment.
    /// </summary>
    public Guid? Equipment_Id { get; set; }
}
