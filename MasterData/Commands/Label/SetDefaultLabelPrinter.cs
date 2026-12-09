namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Sets the Label Printer as default for the Label Template.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class SetDefaultLabelPrinter
    : AppCommandBase<SetDefaultLabelPrinter, SetDefaultLabelPrinter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetDefaultLabelPrinter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetDefaultLabelPrinter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelTemplateId">
        /// The primary key identifier of the Label Template.
        /// </param>
        /// <param name="labelPrinterId">
        /// The primary key identifier of the Label Printer to be set as default for the Label Template.
        /// </param>
        public Request(Guid labelTemplateId, Guid labelPrinterId)
        {
            LabelTemplateId = labelTemplateId;
            LabelPrinterId = labelPrinterId;
        }

        /// <summary>
        /// The primary key identifier of the Label Template.
        /// </summary>
        public Guid LabelTemplateId { get; }

        /// <summary>
        /// The primary key identifier of the Label Printer to be set as default for the Label Template.
        /// </summary>
        public Guid LabelPrinterId { get; }
    }
}
