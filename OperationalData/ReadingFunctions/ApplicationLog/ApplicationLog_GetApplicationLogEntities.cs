using Opcenter.Sdk.OperationalData.Entitys.Types.Foundation;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.ApplicationLog;

/// <summary>
/// Retrieves the Correlation Id and other details to fetch logged application messages.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class ApplicationLog_GetApplicationLogEntities
    : ReadingFunctionBase<ApplicationLog_GetApplicationLogEntities, ApplicationLog_GetApplicationLogEntities.Request, ApplicationLog_GetApplicationLogEntities.Response>
{
    private ApplicationLog_GetApplicationLogEntities()
    {
    }

    /// <summary>
    /// Input parameters for ApplicationLog_GetApplicationLogEntities.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// System date from which application log messages are to be retrieved.
        /// </summary>
        public DateTimeOffset? FromDate { get; init; }

        /// <summary>
        /// System date to which application log messages are to be retrieved.
        /// </summary>
        public DateTimeOffset? ToDate { get; init; }

        /// <summary>
        /// Name of the user for whom application log messages are to be retrieved. Maximum length: 255
        /// </summary>
        public string? User { get; init; }

        /// <summary>
        /// The root command of commands for which application log messages are to be retrieved. Maximum
        /// length: 255
        /// </summary>
        public string? RootCommand { get; init; }
    }

    /// <summary>
    /// One record returned by ApplicationLog_GetApplicationLogEntities.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The root command of the commands that generated the application log messages. Maximum length: 255
        /// </summary>
        public string? RootCommand { get; init; }

        /// <summary>
        /// The system time at which application log messages are generated.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// The name of Functional Block, App or Extension App that owns the application log messages. Maximum
        /// length: 255
        /// </summary>
        public string? Owner { get; init; }

        /// <summary>
        /// The type of application log messages such as Critical, Verbose, Informational, Error or Warning.
        /// </summary>
        public ApplicationLogLevelType? Level { get; init; }

        /// <summary>
        /// The value that aggregates the commands that generated the application log messages. This value is
        /// a combination of RootCommand and CorrelationId. Maximum length: 255
        /// </summary>
        public string? RootCmdCorrleationId { get; init; }

        /// <summary>
        /// The command that generated the application log messages. Maximum length: 255
        /// </summary>
        public string? Command { get; init; }

        /// <summary>
        /// The Guid of the application log message.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// Short name of the root command of the commands that generated the application log messages.
        /// Maximum length: 255
        /// </summary>
        public string? ShortRootCommand { get; init; }

        /// <summary>
        /// Short name of the command that generated the application log messages. Maximum length: 255
        /// </summary>
        public string? ShortCommand { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? ToBeCleaned { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }
    }
}
