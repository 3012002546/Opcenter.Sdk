using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents the list of State Machines associated to Equipment Type.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentTypeStateMachine : Entity<EquipmentTypeStateMachine>
{
    /// <summary>
    /// The natural identifier of the State Machine. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string StateMachineNId { get; set; } = string.Empty;

    /// <summary>
    /// List of State Machines associated to EquipmentType
    /// </summary>
    public EquipmentType? EquipmentType { get; set; }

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
