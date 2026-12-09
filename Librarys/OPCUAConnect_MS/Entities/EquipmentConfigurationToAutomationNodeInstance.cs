namespace Opcenter.Sdk.Librarys.OPCUAConnect_MS.Entities;

/// <summary>
/// Represents the binding between an Equipment Configuration and an Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect, "OPCUAConnect_EquipmentConfigurationToAutomationNodeInstance")]
public class EquipmentConfigurationToAutomationNodeInstance : Entity<EquipmentConfigurationToAutomationNodeInstance>
{
    /// <summary>
    /// The Equipment Configuration entity to which the Automation Node Instance is bound.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentConfiguration? EquipmentConfiguration { get; set; }

    /// <summary>
    /// The natural identifier of the Automation Node Instance that is bound to the Equipment Configuration.
    /// Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string AutomationNodeInstanceNId { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by EquipmentConfiguration.
    /// </summary>
    public Guid? EquipmentConfiguration_Id { get; set; }
}
