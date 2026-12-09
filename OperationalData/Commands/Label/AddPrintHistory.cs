namespace Opcenter.Sdk.OperationalData.Commands.Label;

/// <summary>
/// Command which adds a new Label Print History entity based on the entities used at Print.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class AddPrintHistory
    : AppCommandBase<AddPrintHistory, AddPrintHistory.Request, AddPrintHistory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddPrintHistory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddPrintHistory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelType">
        /// The natural key identifier of the Label Type. Maximum length: 255
        /// </param>
        /// <param name="noOfCopies">
        /// Number of printed copies.
        /// </param>
        public Request(string labelType, int noOfCopies)
        {
            ArgumentNullException.ThrowIfNull(labelType);

            LabelType = labelType;
            NoOfCopies = noOfCopies;
        }

        /// <summary>
        /// The natural key identifier of the Label Type. Maximum length: 255
        /// </summary>
        public string LabelType { get; }

        /// <summary>
        /// The natural key identifier of the Label Template. Maximum length: 255
        /// </summary>
        public string? LabelTemplate { get; init; }

        /// <summary>
        /// The natural key identifier of the Label Printer. Maximum length: 255
        /// </summary>
        public string? LabelPrinter { get; init; }

        /// <summary>
        /// A list of Runtime Tags.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts.RuntimeTag>? LabelTags { get; init; }

        /// <summary>
        /// Number of printed copies.
        /// </summary>
        public int NoOfCopies { get; }
    }

    /// <summary>
    /// The result returned by AddPrintHistory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Label Print History entry.
        /// </summary>
        public Guid? LabelPrintHistoryId { get; init; }
    }
}
