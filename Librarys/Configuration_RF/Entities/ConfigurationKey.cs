using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.Configuration_RF.Entities;

/// <summary>
/// Stores the details related to configuration key.
/// </summary>
[OpcenterApp(OpcenterApps.Configuration)]
public class ConfigurationKey : Entity<ConfigurationKey>
{
    /// <summary>
    /// The data type of configuration key.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Type { get; set; }

    /// <summary>
    /// The value of configuration key.
    /// </summary>
    /// <remarks>
    /// Maximum length is 4000.
    /// </remarks>
    public string? Val { get; set; }

    /// <summary>
    /// The natural identifier of configuration key.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Indicates if the configuration key is protected. If set to True, it cannot be used by
    /// external user, but can be used internally for some configuration.
    /// </summary>
    public bool? IsProtected { get; set; }

    /// <summary>
    /// Indicates if the configuration key contains multiple values.
    /// </summary>
    public bool? IsMultiValue { get; set; }

    /// <summary>
    /// The category of the configuration key, such Engineering or Runtime.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Category { get; set; }

    /// <summary>
    /// The name of configuration key.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information about the Configuration Key.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Description { get; set; }

    /// <summary>
    /// A flag indicating if Configuration Key is system defined.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by ConfigurationAppDomain.
    /// </summary>
    public Guid? ConfigurationAppDomain_Id { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    /// <remarks>
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public ConfigurationAppDomain? ConfigurationAppDomain { get; set; }

    /// <summary>
    /// The logical deletion value of the related ConfigurationAppDomain used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? ConfigurationAppDomain_IsDeleted { get; set; }
}
