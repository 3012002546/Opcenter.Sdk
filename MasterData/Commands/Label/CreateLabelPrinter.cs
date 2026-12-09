namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Creates a Label Printer.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class CreateLabelPrinter
    : AppCommandBase<CreateLabelPrinter, CreateLabelPrinter.Request, CreateLabelPrinter.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateLabelPrinter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateLabelPrinter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Label Printer. Maximum length: 255
        /// </param>
        /// <param name="system">
        /// The type of printing action to be made.
        /// </param>
        /// <param name="systemInformation">
        /// Additional Label Printer system information. Maximum length: 255
        /// </param>
        public Request(
            string nId,
            Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts.LabelingSystemType system,
            string systemInformation)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(systemInformation);

            NId = nId;
            System = system;
            SystemInformation = systemInformation;
        }

        /// <summary>
        /// The natural key identifier of the Label Printer. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Additional information on the Label Printer. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The type of printing action to be made.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts.LabelingSystemType System { get; }

        /// <summary>
        /// Additional Label Printer system information. Maximum length: 255
        /// </summary>
        public string SystemInformation { get; }

        /// <summary>
        /// The name assigned to the Label Printer. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }
    }

    /// <summary>
    /// The result returned by CreateLabelPrinter.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Label Printer.
        /// </summary>
        public Guid? LabelPrinterId { get; init; }
    }
}
