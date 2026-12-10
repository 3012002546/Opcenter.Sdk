using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.EQU_MS.Entities;

namespace Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities;

/// <summary>
/// Represents the binding between an Equipment Type and an Automation Node Type.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect, "OPCUAConnect_EquipmentTypeToAutomationNodeType")]
public class EquipmentTypeToAutomationNodeType : Entity<EquipmentTypeToAutomationNodeType>
{
    /// <summary>
    /// The Equipment Type entity to which the Automation Node Type is bound.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentType? EquipmentType { get; set; }

    /// <summary>
    /// The natural identifier of the Automation Node Type that is bound to the Equipment Type. Maximum
    /// length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string AutomationNodeTypeNId { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by EquipmentType.
    /// </summary>
    public Guid? EquipmentType_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentType used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? EquipmentType_IsDeleted { get; set; }
}
