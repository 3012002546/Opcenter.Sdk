namespace Opcenter.Sdk.OperationalData.Commands.Label;

/// <summary>
/// Command which invokes the Label Printing microservice.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class ReprintLabels
    : AppCommandBase<ReprintLabels, ReprintLabels.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReprintLabels(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReprintLabels.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelPrintHistoryId">
        /// The primary key identifier of the Label Print History to be used at reprint.
        /// </param>
        /// <param name="labelPrinter">
        /// The natural key identifier of the Label Printer to be used at reprint. Maximum length: 255
        /// </param>
        /// <param name="noOfCopies">
        /// The number of copies to reprint.
        /// </param>
        public Request(Guid labelPrintHistoryId, string labelPrinter, int noOfCopies)
        {
            ArgumentNullException.ThrowIfNull(labelPrinter);

            LabelPrintHistoryId = labelPrintHistoryId;
            LabelPrinter = labelPrinter;
            NoOfCopies = noOfCopies;
        }

        /// <summary>
        /// The primary key identifier of the Label Print History to be used at reprint.
        /// </summary>
        public Guid LabelPrintHistoryId { get; }

        /// <summary>
        /// The natural key identifier of the Label Printer to be used at reprint. Maximum length: 255
        /// </summary>
        public string LabelPrinter { get; }

        /// <summary>
        /// The number of copies to reprint.
        /// </summary>
        public int NoOfCopies { get; }

        /// <summary>
        /// The reason for the reprint. Maximum length: 255
        /// </summary>
        public string? Reason { get; init; }
    }
}
