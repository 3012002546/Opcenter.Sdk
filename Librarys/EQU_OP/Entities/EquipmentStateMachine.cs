using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.EQU_OP.Entities;

/// <summary>
/// State Machines associated to Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentStateMachine : Entity<EquipmentStateMachine>
{
    /// <summary>
    /// The status of the Equipment.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// The primary key identifier of the Equipment.
    /// </summary>
    public Equipment? Equipment { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Equipment.
    /// </summary>
    public Guid? Equipment_Id { get; set; }
}
