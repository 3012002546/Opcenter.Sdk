namespace Opcenter.Sdk.ReferenceData.Entitys.Configuration_RF;

/// <summary>
/// Stores the domain related details, where a domain is a topic for which configuration is
/// being done.
/// For example, a domain can be any topic, such as integration with third party applications
/// like Opcenter Laboratory or SIMATIC Batch Integration Layer or any other topic.
/// </summary>
[OpcenterApp(OpcenterApps.Configuration)]
public class ConfigurationAppDomain : Entity<ConfigurationAppDomain>
{
    /// <summary>
    /// The natural identifier of the domain, for example QualityIntegration.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the domain, for example, Opcenter Laboratory Integration.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the domain.
    /// </summary>
    /// <remarks>
    /// For example, the purpose of the domain.
    /// Maximum length is 255.
    /// </remarks>
    public string? Description { get; set; }

    /// <summary>
    /// A flag indicating if Domain is system defined.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsSystemDefined { get; set; }
}
