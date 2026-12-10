using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.ALG_OP.Entities;

/// <summary>
/// Represents the storage of a parameter that repeats multiple times for an application log message. This is
/// a composite entity of the ApplicationLog entity.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public class ApplicationLogParameters : Entity<ApplicationLogParameters>
{
    /// <summary>
    /// The primary key that stores the name of the parameter that repeats multiple times for an application
    /// log message. Maximum length: 100 Part of the logical key in the Opcenter model.
    /// </summary>
    public string ParameterKey { get; set; } = string.Empty;

    /// <summary>
    /// The value of the parameter that repeats multiple times for an application log message. Maximum length:
    /// 512
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The type of the parameter that repeats multiple times for an application log message. Maximum length:
    /// 25
    /// </summary>
    public string? ParameterType { get; set; }

    /// <summary>
    /// Represents the relationship between ApplicationLog and ApplicationLog Parameters entity .
    /// ApplicationLogParameters is a composite entity of the ApplicationLog entity.
    /// </summary>
    public ApplicationLog? ApplicationLog { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by ApplicationLog.
    /// </summary>
    public Guid? ApplicationLog_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related ApplicationLog used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? ApplicationLog_IsDeleted { get; set; }
}
