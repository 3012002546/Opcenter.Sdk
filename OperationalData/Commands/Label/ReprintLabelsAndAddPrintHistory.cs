namespace Opcenter.Sdk.OperationalData.Commands.Label;

/// <summary>
/// Composite command for initiating a Reprint Request and storing its information in a Label Print History
/// entity.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class ReprintLabelsAndAddPrintHistory
    : AppCommandBase<ReprintLabelsAndAddPrintHistory, ReprintLabelsAndAddPrintHistory.Request, ReprintLabelsAndAddPrintHistory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReprintLabelsAndAddPrintHistory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReprintLabelsAndAddPrintHistory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelPrintHistoryId">
        /// The Opcenter LabelPrintHistoryId input field.
        /// </param>
        /// <param name="labelPrinter">
        /// The Opcenter LabelPrinter input field. Maximum length: 255.
        /// </param>
        /// <param name="noOfCopies">
        /// The Opcenter NoOfCopies input field.
        /// </param>
        public Request(Guid labelPrintHistoryId, string labelPrinter, int noOfCopies)
        {
            ArgumentNullException.ThrowIfNull(labelPrinter);

            LabelPrintHistoryId = labelPrintHistoryId;
            LabelPrinter = labelPrinter;
            NoOfCopies = noOfCopies;
        }

        /// <summary>
        /// The Opcenter LabelPrintHistoryId input field.
        /// </summary>
        public Guid LabelPrintHistoryId { get; }

        /// <summary>
        /// The Opcenter LabelPrinter input field. Maximum length: 255.
        /// </summary>
        public string LabelPrinter { get; }

        /// <summary>
        /// The Opcenter NoOfCopies input field.
        /// </summary>
        public int NoOfCopies { get; }

        /// <summary>
        /// The Opcenter Reason input field. Maximum length: 255.
        /// </summary>
        public string? Reason { get; init; }
    }

    /// <summary>
    /// The result returned by ReprintLabelsAndAddPrintHistory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter LabelPrintHistoryId output field.
        /// </summary>
        public Guid? LabelPrintHistoryId { get; init; }
    }
}
