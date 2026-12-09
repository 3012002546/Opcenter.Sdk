namespace Opcenter.Sdk.ReferenceData.UDM_RF;

/// <summary>
/// Defines the entity for which the Numbering Pattern is used.
/// </summary>
public class NumberingPatternEntity : Entity
{
    /// <summary>
    /// The natural key identifier of the Numbering Pattern.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;
}
