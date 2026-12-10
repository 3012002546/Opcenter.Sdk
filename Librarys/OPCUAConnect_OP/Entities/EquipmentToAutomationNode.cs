using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.OPCUAConnect_OP.Entities;

/// <summary>
/// Represents the binding between a piece of Equipment and an Automation Node.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect, "OPCUAConnect_EquipmentToAutomationNode")]
public class EquipmentToAutomationNode : Entity<EquipmentToAutomationNode>
{
    /// <summary>
    /// The Equipment entity to which the Automation Node is bound.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.EQU_OP.Entities.Equipment? Equipment { get; set; }

    /// <summary>
    /// The natural identifier of the Automation Node that is bound to the piece of Equipment. Maximum length:
    /// 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string AutomationNodeNId { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by Equipment.
    /// </summary>
    public Guid? Equipment_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Equipment used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Equipment_IsDeleted { get; set; }
}
