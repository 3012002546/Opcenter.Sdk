using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.SGN_MS.Entities;

/// <summary>
/// Defines a Signal Rule Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public class SignalRuleConfiguration : Entity<SignalRuleConfiguration>
{
    /// <summary>
    /// The type of Signal Rule Configuration. Possible values are Action, Filter, Source, Wiring Maximum
    /// length: 25
    /// </summary>
    public string? ConfigurationType { get; set; }

    /// <summary>
    /// The Signal Rule Configuration json structure. Maximum length: 2147483647
    /// </summary>
    public string? ConfigurationJson { get; set; }

    /// <summary>
    /// The Signal Rule Configuration json structure used to construct the UI. Maximum length: 2147483647
    /// </summary>
    public string? ConfigurationUIJson { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public SignalRule? SignalRule { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by SignalRule.
    /// </summary>
    public Guid? SignalRule_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related SignalRule used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? SignalRule_IsDeleted { get; set; }
}
