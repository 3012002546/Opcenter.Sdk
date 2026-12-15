using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.Librarys.EQU_OP.Entities;

/// <summary>
/// Represents the Equipment in the runtime environment.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public class Equipment : Entity<Equipment>
{
    private List<EquipmentFacet>? _facets;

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

    /// <summary>
    /// The Opcenter StateMachines field.
    /// </summary>
    [PublishedIn(OpcenterApps.Equipment)]
    public List<EquipmentStateMachine>? StateMachines { get; set; }

    /// <summary>
    /// The Opcenter EquipmentGroups field.
    /// </summary>
    [PublishedIn(OpcenterApps.Equipment, OpcenterApps.PICore)]
    public List<EquipmentGroup>? EquipmentGroups { get; set; }

    /// <summary>
    /// The Opcenter EquipmentProperties field.
    /// </summary>
    [PublishedIn(OpcenterApps.Equipment, OpcenterApps.PICore)]
    public List<EquipmentProperty>? EquipmentProperties { get; set; }

    /// <summary>
    /// The facets loaded for this Equipment. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.Equipment, OpcenterApps.Material, OpcenterApps.OPCUAHandshakeForPR, OpcenterApps.PICore, OpcenterApps.PIOrder, OpcenterApps.Task, OpcenterApps.UDM)]
    public List<EquipmentFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<Equipment>.Attach(this, value);
    }
}
