namespace Opcenter.Sdk.OperationalData.Commands.Label;

/// <summary>
/// Command which invokes the Label Printing microservice at runtime.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class PrintLabel
    : AppCommandBase<PrintLabel, PrintLabel.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PrintLabel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PrintLabel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelType">
        /// The natural key identifier of the Label Type. Maximum length: 255
        /// </param>
        public Request(string labelType)
        {
            ArgumentNullException.ThrowIfNull(labelType);

            LabelType = labelType;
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
        /// The number of copies to print.
        /// </summary>
        public int? NoOfCopies { get; init; }
    }
}
