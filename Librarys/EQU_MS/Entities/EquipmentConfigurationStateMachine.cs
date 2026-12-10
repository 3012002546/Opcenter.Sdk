using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// State Machines associated to EquipmentConfiguration
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentConfigurationStateMachine : Entity<EquipmentConfigurationStateMachine>
{
    /// <summary>
    /// The natural identifier of the State Machine. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string StateMachineNId { get; set; } = string.Empty;

    /// <summary>
    /// List of State Machines Associated to EquipmentConfiguration
    /// </summary>
    public EquipmentConfiguration? EquipmentConfiguration { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by EquipmentConfiguration.
    /// </summary>
    public Guid? EquipmentConfiguration_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related EquipmentConfiguration used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? EquipmentConfiguration_IsDeleted { get; set; }
}
