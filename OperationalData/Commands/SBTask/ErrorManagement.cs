namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Receives logs and errors due to operation executions.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ErrorManagement
    : AppCommandBase<ErrorManagement, ErrorManagement.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ErrorManagement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ErrorManagement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="entityName">
        /// The name of the entity. Maximum length: 255
        /// </param>
        /// <param name="action">
        /// The name of the action. Maximum length: 255
        /// </param>
        /// <param name="errorCode">
        /// The code identifying the error.
        /// </param>
        /// <param name="errorDescription">
        /// The description of the error. Maximum length: Max
        /// </param>
        /// <param name="timestamp">
        /// The time when the error occurred.
        /// </param>
        public Request(string entityName, string action, int errorCode, string errorDescription, DateTimeOffset timestamp)
        {
            ArgumentNullException.ThrowIfNull(entityName);
            ArgumentNullException.ThrowIfNull(action);
            ArgumentNullException.ThrowIfNull(errorDescription);

            EntityName = entityName;
            Action = action;
            ErrorCode = errorCode;
            ErrorDescription = errorDescription;
            Timestamp = timestamp;
        }

        /// <summary>
        /// The name of the entity. Maximum length: 255
        /// </summary>
        public string EntityName { get; }

        /// <summary>
        /// The name of the action. Maximum length: 255
        /// </summary>
        public string Action { get; }

        /// <summary>
        /// The code identifying the error.
        /// </summary>
        public int ErrorCode { get; }

        /// <summary>
        /// The description of the error. Maximum length: Max
        /// </summary>
        public string ErrorDescription { get; }

        /// <summary>
        /// The time when the error occurred.
        /// </summary>
        public DateTimeOffset Timestamp { get; }
    }
}
