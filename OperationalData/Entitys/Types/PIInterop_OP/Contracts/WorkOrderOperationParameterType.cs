using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIInterop_OP.Contracts;

/// <summary>
/// Represents the WorkOrderOperationParameterType value used by Opcenter.
/// </summary>
public class WorkOrderOperationParameterType
{
    /// <summary>
    /// The Opcenter WorkOrderOperationNId input field. Maximum length: 255.
    /// </summary>
    public string WorkOrderOperationNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter OperationNId input field. Maximum length: 255.
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The Opcenter OperationRevision input field. Maximum length: 128.
    /// </summary>
    public string? OperationRevision { get; set; }

    /// <summary>
    /// The Opcenter Name input field. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description input field. Maximum length: 512.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter Sequence input field.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter StatusNId input field. Maximum length: 255.
    /// </summary>
    public string? StatusNId { get; set; }

    /// <summary>
    /// The Opcenter StateMachineNId input field. Maximum length: 255.
    /// </summary>
    public string? StateMachineNId { get; set; }

    /// <summary>
    /// The Opcenter ActualEquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? ActualEquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter ActualStartTime input field.
    /// </summary>
    public DateTimeOffset? ActualStartTime { get; set; }

    /// <summary>
    /// The Opcenter ActualEndTime input field.
    /// </summary>
    public DateTimeOffset? ActualEndTime { get; set; }

    /// <summary>
    /// The Opcenter IsInExecutionPropagation input field.
    /// </summary>
    public bool? IsInExecutionPropagation { get; set; }

    /// <summary>
    /// The Opcenter WorkOrderOperationMaterialRequirements input field.
    /// </summary>
    public List<ReferenceWorkOrderOperationMaterialRequirementExtendedParameterType>? WorkOrderOperationMaterialRequirements { get; set; }

    /// <summary>
    /// The Opcenter WorkOrderOperationEquipmentRequirements input field.
    /// </summary>
    public List<ReferenceWorkOrderOperationEquipmentRequirementParameterType>? WorkOrderOperationEquipmentRequirements { get; set; }

    /// <summary>
    /// The Opcenter PlannedStartTime input field.
    /// </summary>
    public DateTimeOffset? PlannedStartTime { get; set; }

    /// <summary>
    /// The Opcenter PlannedEndTime input field.
    /// </summary>
    public DateTimeOffset? PlannedEndTime { get; set; }

    /// <summary>
    /// The Opcenter IsPlannable input field.
    /// </summary>
    public bool? IsPlannable { get; set; }

    /// <summary>
    /// The Opcenter EstimatedDuration input field.
    /// </summary>
    public int? EstimatedDuration { get; set; }
}
