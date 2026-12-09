namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

/// <summary>
/// Represents the OrderOperationParameterType value used by Opcenter.
/// </summary>
public class OrderOperationParameterType
{
    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter OperationNId input field. Maximum length: 255.
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The Opcenter OperationRevision input field. Maximum length: 128.
    /// </summary>
    public string? OperationRevision { get; set; }

    /// <summary>
    /// The Opcenter Description input field. Maximum length: 255.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter Sequence input field.
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// The Opcenter ExecutionPropagation input field.
    /// </summary>
    public bool? ExecutionPropagation { get; set; }

    /// <summary>
    /// The Opcenter AvailableForWorkOrderEnrichment input field.
    /// </summary>
    public bool? AvailableForWorkOrderEnrichment { get; set; }

    /// <summary>
    /// The Opcenter OrderOperationMaterialRequirements input field.
    /// </summary>
    public List<ReferenceOrderOperationMaterialRequirementParameterType>? OrderOperationMaterialRequirements { get; set; }

    /// <summary>
    /// The Opcenter OrderOperationEquipmentRequirements input field.
    /// </summary>
    public List<ReferenceOrderOperationEquipmentRequirementParameterType>? OrderOperationEquipmentRequirements { get; set; }

    /// <summary>
    /// The Opcenter OrderOperationParameterRequirements input field.
    /// </summary>
    public List<OrderOperationParameterRequirementParameterType>? OrderOperationParameterRequirements { get; set; }
}
