namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Logs messages in the Opcenter EX FN Application Log. INTERNAL USE ONLY.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class WriteApplicationLog
    : AppCommandBase<WriteApplicationLog, WriteApplicationLog.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public WriteApplicationLog(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for WriteApplicationLog.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The unique identifier of the Task which the Application Logs are related to.
        /// </param>
        /// <param name="applicationLogs">
        /// The list of Application Logs to be persisted.
        /// </param>
        public Request(
            Guid taskId,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts.ApplicationLog> applicationLogs)
        {
            ArgumentNullException.ThrowIfNull(applicationLogs);

            TaskId = taskId;
            ApplicationLogs = applicationLogs;
        }

        /// <summary>
        /// The unique identifier of the Task which the Application Logs are related to.
        /// </summary>
        public Guid TaskId { get; }

        /// <summary>
        /// The list of Application Logs to be persisted.
        /// </summary>
        public List<global::Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts.ApplicationLog> ApplicationLogs { get; }

        /// <summary>
        /// Defines the owner app of the message. Maximum length: 255
        /// </summary>
        public string? Owner { get; init; }
    }
}
