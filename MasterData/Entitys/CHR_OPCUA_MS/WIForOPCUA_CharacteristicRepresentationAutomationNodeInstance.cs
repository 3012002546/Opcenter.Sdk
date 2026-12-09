namespace Opcenter.Sdk.MasterData.Entitys.CHR_OPCUA_MS;

/// <summary>
/// Stores the Automation Node Instance details associated with a Characteristic Representation (also called
/// Inspection Definition).
/// </summary>
[OpcenterApp(OpcenterApps.WIForOPCUA)]
public class WIForOPCUA_CharacteristicRepresentationAutomationNodeInstance : Entity<WIForOPCUA_CharacteristicRepresentationAutomationNodeInstance>
{
    /// <summary>
    /// The natural identifier of the Equipment used for the Characteristic Representation. Maximum length:
    /// 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The natural identifier of the Automation Node Instance. Maximum length: 255
    /// </summary>
    public string? AutomationNodeInstanceNId { get; set; }

    /// <summary>
    /// The natural identifier of the Automation Node Parameter. Maximum length: 255
    /// </summary>
    public string? AutomationNodeParameterNId { get; set; }

    /// <summary>
    /// Composition that represents the linked Automation Node Instances with parameter for a Characteristic
    /// Representation, if any.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.CHR_MS.CharacteristicRepresentation? CharacteristicRepresentation { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CharacteristicRepresentation.
    /// </summary>
    public Guid? CharacteristicRepresentation_Id { get; set; }
}
