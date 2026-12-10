using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.SGN_MS.Entities;

/// <summary>
/// Contains the Runtime Status of the Signal Rule for each host where it has been deployed.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public class HostSignalRuleRuntimeStatus : Entity<HostSignalRuleRuntimeStatus>
{
    /// <summary>
    /// The Runtime Status of the Signal Rule on the specific Host. Maximum length: 255
    /// </summary>
    public string? RuntimeStatus { get; set; }

    /// <summary>
    /// The time when the Signal Rule Runtime Status has been received from the Host.
    /// </summary>
    public DateTimeOffset? Date { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public SignalRule? SignalRule { get; set; }

    /// <summary>
    /// The last message sent by the Host when deploying the SignalRule. Maximum length: 2000
    /// </summary>
    public string? LastMessage { get; set; }

    /// <summary>
    /// The Name of the Host that sent the information about the Signal Rule Runtime Status. Maximum length:
    /// 255
    /// </summary>
    public string? HostName { get; set; }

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
