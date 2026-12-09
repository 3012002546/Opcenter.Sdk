namespace Opcenter.Sdk.MasterData.Entitys.ProductionHistory_MS.Apps.PIEquipment;

/// <summary>
/// Stores the entity full name and the alias names of all context fields that are associated with the natural
/// identifier of that entity. For example, for Equipment entity: the full name of Equipment entity and the
/// natural identifier of context field associated with the natural identifier of Equipment entity is stored.
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public class PIEquipment_ContextAliasAssociationWithEntity : Entity<PIEquipment_ContextAliasAssociationWithEntity>
{
    /// <summary>
    /// The full name of entity. For example, for Equipment entity the full name is:
    /// Siemens.SimaticIT.OperationalData.EQU_OP.OPModel.DataModel.Equipment Maximum length: 255
    /// </summary>
    public string? EntityFullName { get; set; }

    /// <summary>
    /// The natural identifier of the context field. For example: the natural identifier of context fields can
    /// be EquipmentNId, SourceEquipmentNId, DestinationEquipmentNId for Equipment entity. Maximum length: 255
    /// Part of the logical key in the Opcenter model.
    /// </summary>
    public string ContextFieldNId { get; set; } = string.Empty;

    /// <summary>
    /// The type of the source that represents the context field alias. Maximum length: 512
    /// </summary>
    public string? SourceEntityType { get; set; }
}
