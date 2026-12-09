namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

/// <summary>
/// Represents the ReferenceWorkOrderOperationEquipmentRequirementParameterType value used by Opcenter.
/// </summary>
public class ReferenceWorkOrderOperationEquipmentRequirementParameterType
{
    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter EquipmentGroupNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentGroupNId { get; set; }

    /// <summary>
    /// The Opcenter Sequence input field.
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// The Opcenter RequirementTag input field.
    /// </summary>
    public string? RequirementTag { get; set; }

    /// <summary>
    /// The Opcenter PlannedEquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? PlannedEquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter PlannedSetupStartTime input field.
    /// </summary>
    public DateTimeOffset? PlannedSetupStartTime { get; set; }

    /// <summary>
    /// The Opcenter PlannedSetupEndTime input field.
    /// </summary>
    public DateTimeOffset? PlannedSetupEndTime { get; set; }

    /// <summary>
    /// The Opcenter IsMain input field.
    /// </summary>
    public bool? IsMain { get; set; }
}
