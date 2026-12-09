namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// This is a custom part to be used while creating a NumberingPatternPart.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class CustomPart : Entity<CustomPart>
{
    /// <summary>
    /// A natural identifier for the custom part.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// A name for the custom part.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Entity for which the custom part is defined.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? EntityName { get; set; }

    /// <summary>
    /// The name of the app for which the custom part is defined.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? AppName { get; set; }

    /// <summary>
    /// The property of an Entity for which the custom part is defined.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Field { get; set; }
}
