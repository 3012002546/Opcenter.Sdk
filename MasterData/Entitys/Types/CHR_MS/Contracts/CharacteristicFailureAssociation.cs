namespace Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts;

/// <summary>
/// Represents a Characteristic Failure Association.
/// </summary>
public class CharacteristicFailureAssociation
{
    /// <summary>
    /// The name of the Characteristic Failure Association. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The natural key identifier of the Characteristic Failure Association. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The description of the Characteristic Failure Association. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }
}
