namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

/// <summary>
/// Represents the ReferenceOrderOperationEquipmentRequirementParameterType value used by Opcenter.
/// </summary>
public class ReferenceOrderOperationEquipmentRequirementParameterType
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
    public int? Sequence { get; set; }

    /// <summary>
    /// The Opcenter RequirementTag input field.
    /// </summary>
    public string? RequirementTag { get; set; }
}
