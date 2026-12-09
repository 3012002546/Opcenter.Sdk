namespace Opcenter.Sdk.OperationalData.ReadingFunctions.ApplicationLog;

/// <summary>
/// Retrieves the content of the message such as short text, long text and other details of the logged
/// application messages.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class ApplicationLog_FetchApplicationLogMessages
    : ReadingFunctionBase<ApplicationLog_FetchApplicationLogMessages, ApplicationLog_FetchApplicationLogMessages.Request, ApplicationLog_FetchApplicationLogMessages.Response>
{
    private ApplicationLog_FetchApplicationLogMessages()
    {
    }

    /// <summary>
    /// Input parameters for ApplicationLog_FetchApplicationLogMessages.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The Guid of the application log message.
        /// </param>
        public Request(List<Guid> id)
        {
            ArgumentNullException.ThrowIfNull(id);

            Id = id;
        }

        /// <summary>
        /// The Guid of the application log message.
        /// </summary>
        public List<Guid> Id { get; }
    }

    /// <summary>
    /// One record returned by ApplicationLog_FetchApplicationLogMessages.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// A short text of application log message that has been logged in runtime environment. Maximum
        /// length: 400
        /// </summary>
        public string? ShortMessage { get; init; }

        /// <summary>
        /// A long text of application log message that has been logged in runtime environment. A long text
        /// contains more verbosity than a short text for a message. Maximum length: 400
        /// </summary>
        public string? LongMessage { get; init; }

        /// <summary>
        /// The root command of the commands that generated the application log messages. Maximum length: 255
        /// </summary>
        public string? RootCommand { get; init; }

        /// <summary>
        /// The command that generated the application log messages. Maximum length: 255
        /// </summary>
        public string? Command { get; init; }

        /// <summary>
        /// The system time at which application log messages are generated.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// The value that aggregates the commands that generated the application log messages.
        /// </summary>
        public Guid? CorrelationId { get; init; }

        /// <summary>
        /// The type of application log messages such as Critical, Verbose, Informational, Error or Warning.
        /// Maximum length: 255
        /// </summary>
        public string? Level { get; init; }

        /// <summary>
        /// The name of Functional Block, App or Extension App that owns the application log messages. Maximum
        /// length: 255
        /// </summary>
        public string? Owner { get; init; }

        /// <summary>
        /// Short name of the root command of the commands that generated the application log messages.
        /// Maximum length: 255
        /// </summary>
        public string? ShortRootCommand { get; init; }

        /// <summary>
        /// Short name of the command that generated the application log messages. Maximum length: 255
        /// </summary>
        public string? ShortCommand { get; init; }
    }
}
