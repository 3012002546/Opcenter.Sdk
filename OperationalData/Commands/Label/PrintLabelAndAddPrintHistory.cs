namespace Opcenter.Sdk.OperationalData.Commands.Label;

/// <summary>
/// Composite command for initiating a Print Request and storing its information in a Label Print History
/// entity.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class PrintLabelAndAddPrintHistory
    : AppCommandBase<PrintLabelAndAddPrintHistory, PrintLabelAndAddPrintHistory.Request, PrintLabelAndAddPrintHistory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PrintLabelAndAddPrintHistory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PrintLabelAndAddPrintHistory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelType">
        /// The Opcenter LabelType input field. Maximum length: 255.
        /// </param>
        /// <param name="noOfCopies">
        /// The Opcenter NoOfCopies input field.
        /// </param>
        public Request(string labelType, int noOfCopies)
        {
            ArgumentNullException.ThrowIfNull(labelType);

            LabelType = labelType;
            NoOfCopies = noOfCopies;
        }

        /// <summary>
        /// The Opcenter LabelType input field. Maximum length: 255.
        /// </summary>
        public string LabelType { get; }

        /// <summary>
        /// The Opcenter LabelTemplate input field. Maximum length: 255.
        /// </summary>
        public string? LabelTemplate { get; init; }

        /// <summary>
        /// The Opcenter LabelPrinter input field. Maximum length: 255.
        /// </summary>
        public string? LabelPrinter { get; init; }

        /// <summary>
        /// The Opcenter LabelTags input field.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts.RuntimeTag>? LabelTags { get; init; }

        /// <summary>
        /// The Opcenter NoOfCopies input field.
        /// </summary>
        public int NoOfCopies { get; }
    }

    /// <summary>
    /// The result returned by PrintLabelAndAddPrintHistory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter LabelPrintHistoryId output field.
        /// </summary>
        public Guid? LabelPrintHistoryId { get; init; }
    }
}
