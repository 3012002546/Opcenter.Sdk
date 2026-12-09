namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Defines the entity for which the Numbering Pattern is used.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class NumberingPatternEntity : Entity<NumberingPatternEntity>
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
