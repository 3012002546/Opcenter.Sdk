namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Updates a Label Printer.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class UpdateLabelPrinter
    : AppCommandBase<UpdateLabelPrinter, UpdateLabelPrinter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateLabelPrinter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateLabelPrinter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Label Printer to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Label Printer to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Additional information on the Label Printer. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The type of printing action to be made.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts.LabelingSystemType? System { get; init; }

        /// <summary>
        /// Additional Label Printer system information. Maximum length: 255
        /// </summary>
        public string? SystemInformation { get; init; }

        /// <summary>
        /// The name assigned to the Label Printer. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }
    }
}
