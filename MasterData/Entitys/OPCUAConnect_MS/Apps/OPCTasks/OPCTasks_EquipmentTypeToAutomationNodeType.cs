using Opcenter.Sdk.MasterData.Entitys.EQU_MS;

namespace Opcenter.Sdk.MasterData.Entitys.OPCUAConnect_MS.Apps.OPCTasks;

/// <summary>
/// Represents the binding between an Equipment Type and an Automation Node Type.
/// </summary>
[OpcenterApp(OpcenterApps.OPCTasks)]
public class OPCTasks_EquipmentTypeToAutomationNodeType : Entity<OPCTasks_EquipmentTypeToAutomationNodeType>
{
    /// <summary>
    /// The Equipment Type entity to which the Automation Node Type is bound.
    /// </summary>
    public EquipmentType? EquipmentType { get; set; }

    /// <summary>
    /// The natural identifier of the Automation Node Type that is bound to the Equipment Type. Maximum
    /// length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string AutomationNodeTypeNId { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by EquipmentType.
    /// </summary>
    public Guid? EquipmentType_Id { get; set; }
}
