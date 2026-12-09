namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Checks the status of the OutMsgQueue entity specified by the MessageId and SourceInstance input parameters
/// value, and behaves accordingly.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class TimeoutDownloadStatusChangeRequest
    : AppCommandBase<TimeoutDownloadStatusChangeRequest, TimeoutDownloadStatusChangeRequest.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public TimeoutDownloadStatusChangeRequest(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for TimeoutDownloadStatusChangeRequest.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="messageId">
        /// The identifier of the OutMsgQueue entity.
        /// </param>
        /// <param name="sourceInstance">
        /// The Automation Node Instance natural key identifier. Maximum length: 255
        /// </param>
        /// <param name="timeout">
        /// The number of milliseconds after which the system considers an OutMsgQueue entity as expired.
        /// </param>
        /// <param name="maxRetry">
        /// A number which represents how many Timeout periods the system will wait before considering the
        /// expired OutMsgQueue entity as definitely failed.
        /// </param>
        /// <param name="retryNumber">
        /// A number which represents how many Timeout periods already elapsed since the OutMsgQueue entity
        /// has been created.
        /// </param>
        public Request(long messageId, string sourceInstance, int timeout, int maxRetry, int retryNumber)
        {
            ArgumentNullException.ThrowIfNull(sourceInstance);

            MessageId = messageId;
            SourceInstance = sourceInstance;
            Timeout = timeout;
            MaxRetry = maxRetry;
            RetryNumber = retryNumber;
        }

        /// <summary>
        /// The identifier of the OutMsgQueue entity.
        /// </summary>
        public long MessageId { get; }

        /// <summary>
        /// The Automation Node Instance natural key identifier. Maximum length: 255
        /// </summary>
        public string SourceInstance { get; }

        /// <summary>
        /// The Type of the OutMsgQueue entity. Maximum length: 255
        /// </summary>
        public string? MessageType { get; init; }

        /// <summary>
        /// The status of the OutMsgQueue entity. Maximum length: 255
        /// </summary>
        public string? Status { get; init; }

        /// <summary>
        /// The number of milliseconds after which the system considers an OutMsgQueue entity as expired.
        /// </summary>
        public int Timeout { get; }

        /// <summary>
        /// A number which represents how many Timeout periods the system will wait before considering the
        /// expired OutMsgQueue entity as definitely failed.
        /// </summary>
        public int MaxRetry { get; }

        /// <summary>
        /// A number which represents how many Timeout periods already elapsed since the OutMsgQueue entity
        /// has been created.
        /// </summary>
        public int RetryNumber { get; }
    }
}
