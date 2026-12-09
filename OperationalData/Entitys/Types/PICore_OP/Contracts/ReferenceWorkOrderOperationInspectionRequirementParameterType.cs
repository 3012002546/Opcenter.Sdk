namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

/// <summary>
/// Represents the ReferenceWorkOrderOperationInspectionRequirementParameterType value used by Opcenter.
/// </summary>
public class ReferenceWorkOrderOperationInspectionRequirementParameterType
{
    /// <summary>
    /// The Opcenter CharacteristicRepresentationNId input field. Maximum length: 255.
    /// </summary>
    public string CharacteristicRepresentationNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter CharacteristicRepresentationRevision input field. Maximum length: 128.
    /// </summary>
    public string? CharacteristicRepresentationRevision { get; set; }
}
