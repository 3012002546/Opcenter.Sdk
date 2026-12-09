using Opcenter.Sdk.OperationalData.Entitys.Types.Configuration_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Creates a new instance of Timer scheduler based on the start date, end date and time interval.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddRecurringTimer
    : AppCommandBase<AddRecurringTimer, AddRecurringTimer.Request, AddRecurringTimer.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddRecurringTimer(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddRecurringTimer.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="scheduleMode">
        /// The schedule in terms of days, hours or months to execute the activity. Maximum length: 255
        /// </param>
        /// <param name="frequencyValue">
        /// The value configured as frequency to perform the activity. For example, if Frequency Value is 5
        /// and the activity being performed is inspecting Materials in a Time Based format, then the
        /// inspection will be executed every 5 minutes, given the schedule mode is minutes.
        /// </param>
        /// <param name="timerName">
        /// The unique name of the Timer. Maximum length: 255
        /// </param>
        /// <param name="timerGroupName">
        /// The group name of the Timer. Maximum length: 255
        /// </param>
        /// <param name="appname">
        /// The name of the App for which the Timer is used for. Maximum length: 255
        /// </param>
        public Request(string scheduleMode, int frequencyValue, string timerName, string timerGroupName, string appname)
        {
            ArgumentNullException.ThrowIfNull(scheduleMode);
            ArgumentNullException.ThrowIfNull(timerName);
            ArgumentNullException.ThrowIfNull(timerGroupName);
            ArgumentNullException.ThrowIfNull(appname);

            ScheduleMode = scheduleMode;
            FrequencyValue = frequencyValue;
            TimerName = timerName;
            TimerGroupName = timerGroupName;
            Appname = appname;
        }

        /// <summary>
        /// The start date to be considered for the activity. If start date is not provided then the current
        /// UTC time is considered with a buffer of 2 minutes.
        /// </summary>
        public DateTimeOffset? StartDate { get; init; }

        /// <summary>
        /// The end date to be considered for the activity. If end date is not provided, then it considers a
        /// buffer of 3 days from the start date.
        /// </summary>
        public DateTimeOffset? EndDate { get; init; }

        /// <summary>
        /// The schedule in terms of days, hours or months to execute the activity. Maximum length: 255
        /// </summary>
        public string ScheduleMode { get; }

        /// <summary>
        /// The value configured as frequency to perform the activity. For example, if Frequency Value is 5
        /// and the activity being performed is inspecting Materials in a Time Based format, then the
        /// inspection will be executed every 5 minutes, given the schedule mode is minutes.
        /// </summary>
        public int FrequencyValue { get; }

        /// <summary>
        /// The unique name of the Timer. Maximum length: 255
        /// </summary>
        public string TimerName { get; }

        /// <summary>
        /// The group name of the Timer. Maximum length: 255
        /// </summary>
        public string TimerGroupName { get; }

        /// <summary>
        /// The name of the App for which the Timer is used for. Maximum length: 255
        /// </summary>
        public string Appname { get; }

        /// <summary>
        /// The contextual information stored in a list of key value pair. The keys can be from UserField1 to
        /// UserField10.
        /// </summary>
        public List<KeyMultiValueParameterType>? Context { get; init; }
    }

    /// <summary>
    /// The result returned by AddRecurringTimer.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the Timer definition.
        /// </summary>
        public Guid? TimerId { get; init; }
    }
}
