namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Adds Label Printers to the Label Template.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class AddPrinterToTemplate
    : AppCommandBase<AddPrinterToTemplate, AddPrinterToTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddPrinterToTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddPrinterToTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelPrinterId">
        /// The list of primary key identifiers of the Label Printers to be added to a Label Template.
        /// </param>
        /// <param name="labelTemplateId">
        /// The primary key identifier of the Label Template.
        /// </param>
        public Request(List<Guid> labelPrinterId, Guid labelTemplateId)
        {
            ArgumentNullException.ThrowIfNull(labelPrinterId);

            LabelPrinterId = labelPrinterId;
            LabelTemplateId = labelTemplateId;
        }

        /// <summary>
        /// The list of primary key identifiers of the Label Printers to be added to a Label Template.
        /// </summary>
        public List<Guid> LabelPrinterId { get; }

        /// <summary>
        /// The primary key identifier of the Label Template.
        /// </summary>
        public Guid LabelTemplateId { get; }
    }
}
