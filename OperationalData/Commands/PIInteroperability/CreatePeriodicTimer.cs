namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Creates a periodic timer that can be used to fire an event.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class CreatePeriodicTimer
    : AppCommandBase<CreatePeriodicTimer, CreatePeriodicTimer.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreatePeriodicTimer(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreatePeriodicTimer.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="timerUniqueName">
        /// The name of the timer: it must be univocal. Maximum length: 255
        /// </param>
        public Request(string timerUniqueName)
        {
            ArgumentNullException.ThrowIfNull(timerUniqueName);

            TimerUniqueName = timerUniqueName;
        }

        /// <summary>
        /// The number of hours of the timer interval.
        /// </summary>
        public int? Hours { get; init; }

        /// <summary>
        /// The number of minutes of the timer interval.
        /// </summary>
        public int? Minutes { get; init; }

        /// <summary>
        /// The number of seconds of the timer interval.
        /// </summary>
        public int? Seconds { get; init; }

        /// <summary>
        /// The name of the timer: it must be univocal. Maximum length: 255
        /// </summary>
        public string TimerUniqueName { get; }

        /// <summary>
        /// The start time of the timer interval.
        /// </summary>
        public DateTimeOffset? StartTime { get; init; }

        /// <summary>
        /// The end time of the timer interval.
        /// </summary>
        public DateTimeOffset? EndTime { get; init; }
    }
}
