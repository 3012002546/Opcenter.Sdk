using Opcenter.Sdk.OperationalData.Entitys.Types.Configuration_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Pauses or deletes the instance of Timer scheduler.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class PauseRecurringTimer
    : AppCommandBase<PauseRecurringTimer, PauseRecurringTimer.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PauseRecurringTimer(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PauseRecurringTimer.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique name of the Timer. Maximum length: 255
        /// </summary>
        public string? TimerName { get; init; }

        /// <summary>
        /// The group name of the Timer. Maximum length: 255
        /// </summary>
        public string? TimerGroupName { get; init; }

        /// <summary>
        /// The contextual information stored in a list of key value pair. The keys can be from UserField1 to
        /// UserField10.
        /// </summary>
        public List<KeyMultiValueParameterType>? Context { get; init; }

        /// <summary>
        /// The name of the App for which the Timer is used for. Maximum length: 255
        /// </summary>
        public string? Appname { get; init; }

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
        /// The identifier of the Timer.
        /// </summary>
        public Guid? TimerId { get; init; }
    }
}
