namespace Opcenter.Sdk.OperationalData.Entitys.Types.UDM_OP.Contracts;

/// <summary>
/// Represents the ReferenceWorkOrderOperationParameterType value used by Opcenter.
/// </summary>
public class ReferenceWorkOrderOperationParameterType
{
    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string NId { get; set; } = string.Empty;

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
    /// The Opcenter OperationNId input field. Maximum length: 255.
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The Opcenter OperationRevision input field. Maximum length: 128.
    /// </summary>
    public string? OperationRevision { get; set; }

    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter StateMachineNId input field. Maximum length: 255.
    /// </summary>
    public string? StateMachineNId { get; set; }

    /// <summary>
    /// The Opcenter StatusNId input field. Maximum length: 255.
    /// </summary>
    public string? StatusNId { get; set; }
}
