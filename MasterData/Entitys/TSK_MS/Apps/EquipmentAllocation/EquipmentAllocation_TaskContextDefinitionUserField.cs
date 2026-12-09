using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.TSK_MS.Apps.EquipmentAllocation;

/// <summary>
/// Defines the User Field related to a Task Context Definition entity.
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentAllocation)]
public class EquipmentAllocation_TaskContextDefinitionUserField : Entity<EquipmentAllocation_TaskContextDefinitionUserField>
{
    /// <summary>
    /// The natural key identifier of the Task Context Definition User Field. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Task Context Definition User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public EquipmentAllocation_TaskContextDefinition? TaskContextDefinition { get; set; }

    /// <summary>
    /// The type of the Task Context Definition User Field.
    /// </summary>
    public SupportedTypes UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TaskContextDefinition.
    /// </summary>
    public Guid? TaskContextDefinition_Id { get; set; }
}
