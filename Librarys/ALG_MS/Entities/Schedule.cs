using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.ALG_MS.Entities;

/// <summary>
/// Defines a Schedule for the maintenance configuration.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public class Schedule : Entity<Schedule>
{
    /// <summary>
    /// The Natural Key Identifier for the Schedule. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Name assigned to the Schedule. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Schedule. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Flag indicating if the Schedule has been created by the system. If set to true, the Schedule cannot be
    /// deleted. Default: false
    /// </summary>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// Indicates the End Date for the Schedule.
    /// </summary>
    public DateTimeOffset? EndDate { get; set; }

    /// <summary>
    /// Indicates the TimeZone of the Schedule. Maximum length: 255
    /// </summary>
    public string? TimeZoneInfo { get; set; }

    /// <summary>
    /// Indicates the number days or the number of hours for recurring the Schedule. Range: from 1 to 999
    /// </summary>
    public int? Recurrence { get; set; }

    /// <summary>
    /// Indicates the type of the Recurrence. Is one of the following: 0 = Hourly, 1 = Daily, 2 = Weekly.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ALG_MS.Reading.RecurrencyType? RecurrenceType { get; set; }

    /// <summary>
    /// Indicates the comma seperated days of the week on which the schedule will be active. Maximum length:
    /// 255
    /// </summary>
    public string? ActiveDays { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public Rule? Rule { get; set; }

    /// <summary>
    /// Indicates the StartDate for the Schedule.
    /// </summary>
    public DateTimeOffset? StartDate { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Rule.
    /// </summary>
    public Guid? Rule_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Rule used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Rule_IsDeleted { get; set; }
}
