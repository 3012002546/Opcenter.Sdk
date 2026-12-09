namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// To create application log messages.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_CreateApplicationLogFromSignal
    : AppCommandBase<PIMaterial_CreateApplicationLogFromSignal, PIMaterial_CreateApplicationLogFromSignal.Request, PIMaterial_CreateApplicationLogFromSignal.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_CreateApplicationLogFromSignal(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_CreateApplicationLogFromSignal.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="messageId">
        /// The identifier of the application log message.
        /// </param>
        /// <param name="owner">
        /// Name of Functional Block or App or Extension App that owns the application log message. Maximum
        /// length: 255
        /// </param>
        /// <param name="timestamp">
        /// The system time at which application log message is recorded.
        /// </param>
        public Request(int messageId, string owner, DateTimeOffset timestamp)
        {
            ArgumentNullException.ThrowIfNull(owner);

            MessageId = messageId;
            Owner = owner;
            Timestamp = timestamp;
        }

        /// <summary>
        /// The identifier of the application log message.
        /// </summary>
        public int MessageId { get; }

        /// <summary>
        /// Name of Functional Block or App or Extension App that owns the application log message. Maximum
        /// length: 255
        /// </summary>
        public string Owner { get; }

        /// <summary>
        /// The system time at which application log message is recorded.
        /// </summary>
        public DateTimeOffset Timestamp { get; }

        /// <summary>
        /// The root command of the commands that generated the application log messages. Maximum length: 255
        /// </summary>
        public string? RootCommand { get; init; }

        /// <summary>
        /// The command that generated the application log messages. Maximum length: 255
        /// </summary>
        public string? Command { get; init; }

        /// <summary>
        /// The environment where the event occurred. It is defined during the environment configuration phase
        /// (see Opcenter Execution Foundation Installation Guide). Maximum length: 255
        /// </summary>
        public string? Environment { get; init; }

        /// <summary>
        /// Full name of the user who performed the event. Maximum length: 255
        /// </summary>
        public string? User { get; init; }

        /// <summary>
        /// The value of the CorrelationId, which aggregates the messages generated during the command
        /// execution.
        /// </summary>
        public Guid? CorrelationId { get; init; }

        /// <summary>
        /// The list of application log parameters, in JSON format. Maximum length: Max
        /// </summary>
        public string? AppLogParamsJson { get; init; }
    }

    /// <summary>
    /// The result returned by PIMaterial_CreateApplicationLogFromSignal.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of application log message.
        /// </summary>
        public Guid? ApplicationLogId { get; init; }
    }
}
