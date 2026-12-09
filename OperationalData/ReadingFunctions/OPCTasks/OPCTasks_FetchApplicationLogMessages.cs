namespace Opcenter.Sdk.OperationalData.ReadingFunctions.OPCTasks;

/// <summary>
/// Retrieves the Application Logs related to the specified Task.
/// </summary>
[OpcenterApp(OpcenterApps.OPCTasks)]
public sealed class OPCTasks_FetchApplicationLogMessages
    : ReadingFunctionBase<OPCTasks_FetchApplicationLogMessages, OPCTasks_FetchApplicationLogMessages.Request, OPCTasks_FetchApplicationLogMessages.Response>
{
    private OPCTasks_FetchApplicationLogMessages()
    {
    }

    /// <summary>
    /// Input parameters for OPCTasks_FetchApplicationLogMessages.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The unique identifier of the Task which the Application Logs are related to.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The unique identifier of the Task which the Application Logs are related to.
        /// </summary>
        public Guid TaskId { get; }
    }

    /// <summary>
    /// One record returned by OPCTasks_FetchApplicationLogMessages.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// A short text of application log message that has been logged in runtime environment. Maximum
        /// length: Max
        /// </summary>
        public string? ShortMessage { get; init; }

        /// <summary>
        /// A long text of application log message that has been logged in runtime environment. A long text
        /// contains more verbosity than a short text for a message. Maximum length: Max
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

        /// <summary>
        /// The code identifying the application log message.
        /// </summary>
        public int? MessageId { get; init; }

        /// <summary>
        /// The natural identifier of the Task Parameter which the application log message optionally refers
        /// to. Maximum length: 255
        /// </summary>
        public string? TaskParameterNId { get; init; }

        /// <summary>
        /// The User calling the RootCommand which has generated the Application Log. Maximum length: 255
        /// </summary>
        public string? User { get; init; }
    }
}
