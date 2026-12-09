namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Command to update the Schedule.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class UpdateSchedule
    : AppCommandBase<UpdateSchedule, UpdateSchedule.Request, UpdateSchedule.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSchedule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSchedule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Schedule to be updated.
        /// </param>
        /// <param name="startDate">
        /// StartDate of the Schedule to be updated.
        /// </param>
        public Request(Guid id, DateTimeOffset startDate)
        {
            Id = id;
            StartDate = startDate;
        }

        /// <summary>
        /// The primary key identifier of the Schedule to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Name to be updated for the Rule. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description to be updated for the Schedule. Maximum length: 512
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// TimeZoneInfo of the Schedule to be updated. Maximum length: 255
        /// </summary>
        public string? TimeZoneInfo { get; init; }

        /// <summary>
        /// StartDate of the Schedule to be updated.
        /// </summary>
        public DateTimeOffset StartDate { get; }

        /// <summary>
        /// EndDate of the Schedule to be updated.
        /// </summary>
        public DateTimeOffset? EndDate { get; init; }

        /// <summary>
        /// Number of days / hours as the recurrence of the Schedule. Range: from 1 to 999
        /// </summary>
        public int? Recurrence { get; init; }

        /// <summary>
        /// Recurrence type to be updated for the Schedule. Can be one of Hourly, Daily or Weekly.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ALG_MS.Contracts.RecurrencyType? RecurrenceType { get; init; }

        /// <summary>
        /// Active days of the Schedule to be updated. Maximum length: 255
        /// </summary>
        public string? ActiveDays { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateSchedule.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Rule.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
