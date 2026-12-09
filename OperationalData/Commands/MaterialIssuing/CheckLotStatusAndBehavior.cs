namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Checks the status of the Lot given as input parameter. The command may return the following error codes:
/// *Error -12207 : Lot not found or no status associated with it.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class CheckLotStatusAndBehavior
    : AppCommandBase<CheckLotStatusAndBehavior, CheckLotStatusAndBehavior.Request, CheckLotStatusAndBehavior.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CheckLotStatusAndBehavior(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CheckLotStatusAndBehavior.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="lotNId">
        /// The natural identifier of the Lot. Maximum length: 255
        /// </param>
        public Request(string lotNId)
        {
            ArgumentNullException.ThrowIfNull(lotNId);

            LotNId = lotNId;
        }

        /// <summary>
        /// The natural identifier of the Lot. Maximum length: 255
        /// </summary>
        public string LotNId { get; }
    }

    /// <summary>
    /// The result returned by CheckLotStatusAndBehavior.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The natural identifier of the current Lot Status. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// True if the Lot status is associated to CanBePrepared behavior; false, otherwise.
        /// </summary>
        public bool? CanBePrepared { get; init; }

        /// <summary>
        /// True if the Lot status is associated to CanBeConsumed behavior; false, otherwise.
        /// </summary>
        public bool? CanBeConsumed { get; init; }
    }
}
