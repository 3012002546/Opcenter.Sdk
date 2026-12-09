namespace Opcenter.Sdk.MasterData.Entitys.Types.ALG_MS.Contracts;

/// <summary>
/// Parameter type for representing the Schedule in the UpdateRule command.
/// </summary>
public class ScheduleParameterType
{
    /// <summary>
    /// The Natural Key Identifier for the Schedule. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Name assigned to the Schedule. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Schedule. Maximum length: 512
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates the StartDate for the Schedule.
    /// </summary>
    public DateTimeOffset StartDate { get; set; }

    /// <summary>
    /// Indicates the End Date for the Schedule.
    /// </summary>
    public DateTimeOffset? EndDate { get; set; }

    /// <summary>
    /// Indicates the TimeZone for the Schedule. Maximum length: 255
    /// </summary>
    public string? TimeZoneInfo { get; set; }

    /// <summary>
    /// Indicates the type of the Recurrence. Is one of the following: 0 = Hourly, 1 = Daily, 2 = Weekly.
    /// </summary>
    public RecurrencyType? RecurrencyType { get; set; }

    /// <summary>
    /// Indicates the number days or the number of hours for recurring the Schedule.
    /// </summary>
    public int? Recurrence { get; set; }

    /// <summary>
    /// Indicates the comma seperated days of the week on which the schedule will be active. Maximum length:
    /// 255
    /// </summary>
    public string? ActiveDays { get; set; }
}
