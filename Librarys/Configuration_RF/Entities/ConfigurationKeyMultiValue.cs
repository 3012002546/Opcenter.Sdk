using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.Configuration_RF.Entities;

/// <summary>
/// Stores multiple values of configuration key.
/// </summary>
[OpcenterApp(OpcenterApps.Configuration)]
public class ConfigurationKeyMultiValue : Entity<ConfigurationKeyMultiValue>
{
    /// <summary>
    /// The natural identifier of configuration key.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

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
    /// The name of the Configuration Key.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information of the Configuration Key.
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
    /// Identifier of the entity referenced by ConfigurationKey.
    /// </summary>
    public Guid? ConfigurationKey_Id { get; set; }

    /// <summary>
    /// One ConfigurationKey entity can be related to many ConfigurationKeyMultiValue entities.
    /// </summary>
    public ConfigurationKey? ConfigurationKey { get; set; }

    /// <summary>
    /// The logical deletion value of the related ConfigurationKey used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? ConfigurationKey_IsDeleted { get; set; }
}
