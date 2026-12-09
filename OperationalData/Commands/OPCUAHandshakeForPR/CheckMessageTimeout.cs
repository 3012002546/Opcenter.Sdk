namespace Opcenter.Sdk.OperationalData.Commands.OPCUAHandshakeForPR;

/// <summary>
/// Collects all OutMsgQueue entities which have not been deleted yet from database and have been available
/// for a period of time greater than the value of the Timeout parameter set as input of the command. The
/// commands fire the MessageTimeoutCheckRequested event for each of the retrieved entities.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAHandshakeForPR)]
public sealed class CheckMessageTimeout
    : AppCommandBase<CheckMessageTimeout, CheckMessageTimeout.Request, CheckMessageTimeout.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CheckMessageTimeout(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CheckMessageTimeout.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="timeout">
        /// The number of milliseconds after which the system considers an OutMsgQueue entity as expired.
        /// </param>
        /// <param name="maxRetry">
        /// A number which represents how many Timeout periods the system will wait before considering the
        /// expired OutMsgQueue entity as definitely failed.
        /// </param>
        public Request(int timeout, int maxRetry)
        {
            Timeout = timeout;
            MaxRetry = maxRetry;
        }

        /// <summary>
        /// The number of milliseconds after which the system considers an OutMsgQueue entity as expired.
        /// </summary>
        public int Timeout { get; }

        /// <summary>
        /// A number which represents how many Timeout periods the system will wait before considering the
        /// expired OutMsgQueue entity as definitely failed.
        /// </summary>
        public int MaxRetry { get; }
    }

    /// <summary>
    /// The result returned by CheckMessageTimeout.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of natural key identifier of the expired OutMsgQueue entities.
        /// </summary>
        public List<Guid>? ExpiredMessageIds { get; init; }

        /// <summary>
        /// The number of expired OutMsgQueue entities.
        /// </summary>
        public int? NoOfExpiredMessages { get; init; }
    }
}
