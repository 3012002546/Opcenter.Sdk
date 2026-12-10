using System.Text.Json.Serialization;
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

    /// <summary>
    /// The logical deletion value of the related Equipment used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Equipment_IsDeleted { get; set; }
}
