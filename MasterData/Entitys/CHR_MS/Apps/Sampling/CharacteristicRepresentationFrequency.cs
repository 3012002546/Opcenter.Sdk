namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS.Apps.Sampling;

/// <summary>
/// Defines the Frequency Type for Quality Execution.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public class CharacteristicRepresentationFrequency : Entity<CharacteristicRepresentationFrequency>
{
    /// <summary>
    /// Natural Identifier of the Characteristic Representation Frequency. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Name of the Characteristic Representation Frequency.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Description of the Characteristic Representation Frequency.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter CharacteristicRepresentation field.
    /// </summary>
    public List<CharacteristicRepresentation>? CharacteristicRepresentation { get; set; }
}
