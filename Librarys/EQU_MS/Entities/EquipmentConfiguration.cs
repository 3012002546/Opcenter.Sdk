using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.EQU_MS.Entities;

/// <summary>
/// Represents the Equipment in the engineering environment.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class EquipmentConfiguration : Entity<EquipmentConfiguration>
{
    private List<EquipmentConfigurationFacet>? _facets;

    /// <summary>
    /// The natural key identifier of the Equipment Configuration. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Equipment Configuration.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Equipment Configuration.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the related Equipment Type. Maximum length: 255
    /// </summary>
    public string? EquipmentTypeNId { get; set; }

    /// <summary>
    /// The natural key identifier of the EquipmentLevel. Maximum length: 255
    /// </summary>
    public string? LevelNId { get; set; }

    /// <summary>
    /// The Opcenter StateMachines field.
    /// </summary>
    [PublishedIn(OpcenterApps.Equipment)]
    public List<EquipmentConfigurationStateMachine>? StateMachines { get; set; }

    /// <summary>
    /// The Opcenter EquipmentGroupConfigurations field.
    /// </summary>
    [PublishedIn(OpcenterApps.Equipment, OpcenterApps.PICore)]
    public List<EquipmentGroupConfiguration>? EquipmentGroupConfigurations { get; set; }

    /// <summary>
    /// The Opcenter EquipmentConfigurationProperties field.
    /// </summary>
    [PublishedIn(OpcenterApps.Equipment, OpcenterApps.WorkInstruction)]
    public List<EquipmentConfigurationProperty>? EquipmentConfigurationProperties { get; set; }

    /// <summary>
    /// The facets loaded for this EquipmentConfiguration. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.Equipment, OpcenterApps.PICore, OpcenterApps.PIOrder, OpcenterApps.UDM, OpcenterApps.WorkInstruction)]
    public List<EquipmentConfigurationFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<EquipmentConfiguration>.Attach(this, value);
    }
}
