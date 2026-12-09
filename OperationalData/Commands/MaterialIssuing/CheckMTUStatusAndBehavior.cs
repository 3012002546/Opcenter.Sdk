namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Checks the status of the MTU. The command may return the followind error codes: *Error -12208 : MTU not
/// found or no status associated with it.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class CheckMTUStatusAndBehavior
    : AppCommandBase<CheckMTUStatusAndBehavior, CheckMTUStatusAndBehavior.Request, CheckMTUStatusAndBehavior.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CheckMTUStatusAndBehavior(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CheckMTUStatusAndBehavior.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUNId">
        /// The natural identifier of the MTU. Maximum length: 255
        /// </param>
        public Request(string mTUNId)
        {
            ArgumentNullException.ThrowIfNull(mTUNId);

            MTUNId = mTUNId;
        }

        /// <summary>
        /// The natural identifier of the MTU. Maximum length: 255
        /// </summary>
        public string MTUNId { get; }
    }

    /// <summary>
    /// The result returned by CheckMTUStatusAndBehavior.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The natural identifier of the MTU Status. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// True if the MTU status is associated to CanBePrepared behavior; false, otherwise.
        /// </summary>
        public bool? CanBePrepared { get; init; }

        /// <summary>
        /// True if the MTU status is associated to CanBeConsumed behavior; false, otherwise.
        /// </summary>
        public bool? CanBeConsumed { get; init; }
    }
}
