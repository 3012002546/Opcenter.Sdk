namespace Opcenter.Sdk.ReferenceData.Entitys.ProductionContext_RF;

/// <summary>
/// Represents a custom Production Context, that is a set of criteria a User can define to
/// retrieve the Tasks of interest. It can be saved and retrieved.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class ProductionContext : Entity<ProductionContext>
{
    /// <summary>
    /// The App inside of which the Production Context applies.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string Application { get; set; } = string.Empty;

    /// <summary>
    /// The UI Element to which the Production Context applies.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string Element { get; set; } = string.Empty;

    /// <summary>
    /// The Module to which the Production Context applies.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string Module { get; set; } = string.Empty;

    /// <summary>
    /// The UI Module (screen) to which the Production Context applies.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string Screen { get; set; } = string.Empty;

    /// <summary>
    /// The User who owns the Production Context.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string UserName { get; set; } = string.Empty;
}
