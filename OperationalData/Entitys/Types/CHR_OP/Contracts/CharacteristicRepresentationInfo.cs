namespace Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

/// <summary>
/// Represents the CharacteristicRepresentationInfo value used by Opcenter.
/// </summary>
public class CharacteristicRepresentationInfo
{
    /// <summary>
    /// The Opcenter CharacteristicRepresentationId input field.
    /// </summary>
    public Guid CharacteristicRepresentationId { get; set; }

    /// <summary>
    /// The Opcenter RuntimeChrRepresentationNId input field. Maximum length: 255.
    /// </summary>
    public string RuntimeChrRepresentationNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Label input field. Maximum length: 255.
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// The Opcenter CharacteristicRepresentationRevision input field. Maximum length: 255.
    /// </summary>
    public string? CharacteristicRepresentationRevision { get; set; }

    /// <summary>
    /// The Opcenter ReferencedOperation input field. Maximum length: 255.
    /// </summary>
    public string? ReferencedOperation { get; set; }
}
