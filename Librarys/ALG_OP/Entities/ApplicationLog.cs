using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.ALG_OP.Entities;

/// <summary>
/// Represents the storage of attributes of each application log message to the database in the runtime
/// environment.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public class ApplicationLog : Entity<ApplicationLog>
{
    private List<ApplicationLogFacet>? _facets;

    /// <summary>
    /// Name of Functional Block or App or Extension App that owns the application log message. Maximum
    /// length: 255
    /// </summary>
    public string? Owner { get; set; }

    /// <summary>
    /// The root command of the commands that generated the application log messages. Maximum length: 255
    /// </summary>
    public string? RootCommand { get; set; }

    /// <summary>
    /// The command that generated the application log messages. Maximum length: 255
    /// </summary>
    public string? Command { get; set; }

    /// <summary>
    /// The environment where the event occurred. It is defined during the environment configuration phase
    /// (see Opcenter Execution Foundation Installation Guide). Maximum length: 255
    /// </summary>
    public string? Environment { get; set; }

    /// <summary>
    /// Full name of the user who performed the event. Maximum length: 255
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// Short name of the root command of the commands that generated the application log messages. Maximum
    /// length: 255
    /// </summary>
    public string? ShortRootCommand { get; set; }

    /// <summary>
    /// Short name of the command that generated the application log messages. Maximum length: 255
    /// </summary>
    public string? ShortCommand { get; set; }

    /// <summary>
    /// The concatenated value of shortrootcommand and Correlationid Maximum length: 295
    /// </summary>
    public string? RootCmdCorrelationId { get; set; }

    /// <summary>
    /// The identifier of the application log message.
    /// </summary>
    public int? MessageId { get; set; }

    /// <summary>
    /// The system time at which application log message is recorded.
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// The value of the CorrelationId, which aggregates the messages generated during the command execution.
    /// </summary>
    public Guid? CorrelationId { get; set; }

    /// <summary>
    /// The Opcenter ApplicationLogParameters field.
    /// </summary>
    public List<ApplicationLogParameters>? ApplicationLogParameters { get; set; }

    /// <summary>
    /// The facets loaded for this ApplicationLog. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.ApplicationLog)]
    public List<ApplicationLogFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<ApplicationLog>.Attach(this, value);
    }
}
