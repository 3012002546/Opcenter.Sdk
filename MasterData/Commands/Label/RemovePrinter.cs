namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Removes the Label Printer from the Label Template.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class RemovePrinter
    : AppCommandBase<RemovePrinter, RemovePrinter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RemovePrinter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RemovePrinter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelPrinterId">
        /// The primary key identifier of the Label Printer to be removed from the Label Template.
        /// </param>
        /// <param name="labelTemplateId">
        /// The primary key identifier of the Label Template.
        /// </param>
        public Request(Guid labelPrinterId, Guid labelTemplateId)
        {
            LabelPrinterId = labelPrinterId;
            LabelTemplateId = labelTemplateId;
        }

        /// <summary>
        /// The primary key identifier of the Label Printer to be removed from the Label Template.
        /// </summary>
        public Guid LabelPrinterId { get; }

        /// <summary>
        /// The primary key identifier of the Label Template.
        /// </summary>
        public Guid LabelTemplateId { get; }
    }
}
