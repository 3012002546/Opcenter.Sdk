namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Adds a record to the ControlTaskNotification entity: it is linked to a SBTask.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class CreateControlTaskNotification
    : AppCommandBase<CreateControlTaskNotification, CreateControlTaskNotification.Request, CreateControlTaskNotification.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateControlTaskNotification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateControlTaskNotification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The identifier of the SBTask.
        /// </param>
        /// <param name="code">
        /// The notification code. Maximum length: 255
        /// </param>
        /// <param name="message">
        /// The notification description. Maximum length: Max
        /// </param>
        public Request(Guid taskId, string code, string message)
        {
            ArgumentNullException.ThrowIfNull(code);
            ArgumentNullException.ThrowIfNull(message);

            TaskId = taskId;
            Code = code;
            Message = message;
        }

        /// <summary>
        /// The identifier of the SBTask.
        /// </summary>
        public Guid TaskId { get; }

        /// <summary>
        /// The operation that has caused the error. Maximum length: 255
        /// </summary>
        public string? Action { get; init; }

        /// <summary>
        /// The notification code. Maximum length: 255
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// The notification description. Maximum length: Max
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Time when the notification has occurred.
        /// </summary>
        public DateTimeOffset? TimeStamp { get; init; }
    }

    /// <summary>
    /// The result returned by CreateControlTaskNotification.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the control task notification that has been created.
        /// </summary>
        public Guid? ControlTaskNotificationId { get; init; }
    }
}
