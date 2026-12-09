namespace Opcenter.Sdk.OperationalData.Commands.Label;

/// <summary>
/// Command which adds a new Label Print History entity based on the entities used at Reprint.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class AddReprintHistory
    : AppCommandBase<AddReprintHistory, AddReprintHistory.Request, AddReprintHistory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddReprintHistory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddReprintHistory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelPrintHistoryId">
        /// The primary key identifier of the Label Print History.
        /// </param>
        /// <param name="labelPrinter">
        /// The natural key identifier of the Label Printer. Maximum length: 255
        /// </param>
        /// <param name="noOfCopies">
        /// Number of printed copies.
        /// </param>
        public Request(Guid labelPrintHistoryId, string labelPrinter, int noOfCopies)
        {
            ArgumentNullException.ThrowIfNull(labelPrinter);

            LabelPrintHistoryId = labelPrintHistoryId;
            LabelPrinter = labelPrinter;
            NoOfCopies = noOfCopies;
        }

        /// <summary>
        /// The primary key identifier of the Label Print History.
        /// </summary>
        public Guid LabelPrintHistoryId { get; }

        /// <summary>
        /// The natural key identifier of the Label Printer. Maximum length: 255
        /// </summary>
        public string LabelPrinter { get; }

        /// <summary>
        /// The reason for the reprint. Maximum length: 255
        /// </summary>
        public string? Reason { get; init; }

        /// <summary>
        /// Number of printed copies.
        /// </summary>
        public int NoOfCopies { get; }
    }

    /// <summary>
    /// The result returned by AddReprintHistory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Label Print History entry.
        /// </summary>
        public Guid? LabelPrintHistoryId { get; init; }
    }
}
