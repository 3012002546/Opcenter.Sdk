namespace Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

/// <summary>
/// Represents the AcquisitionValueType value used by Opcenter.
/// </summary>
public class AcquisitionValueType
{
    /// <summary>
    /// The Opcenter RuntimeCharId input field.
    /// </summary>
    public Guid RuntimeCharId { get; set; }

    /// <summary>
    /// The Opcenter RuntimeCharValue input field. Maximum length: 255.
    /// </summary>
    public string RuntimeCharValue { get; set; } = string.Empty;
}
