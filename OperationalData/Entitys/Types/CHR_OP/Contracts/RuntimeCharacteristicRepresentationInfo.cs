namespace Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

/// <summary>
/// Represents the RuntimeCharacteristicRepresentationInfo value used by Opcenter.
/// </summary>
public class RuntimeCharacteristicRepresentationInfo
{
    /// <summary>
    /// The Opcenter CharacteristicRepresentationNId input field. Maximum length: 255.
    /// </summary>
    public string CharacteristicRepresentationNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter CharacteristicRepresentationRevision input field. Maximum length: 255.
    /// </summary>
    public string CharacteristicRepresentationRevision { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string EquipmentNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PartBasedInspectionExecutionCriteriaNId input field. Maximum length: 255.
    /// </summary>
    public string PartBasedInspectionExecutionCriteriaNId { get; set; } = string.Empty;
}
