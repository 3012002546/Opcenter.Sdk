namespace Opcenter.Sdk.MasterData.Commands.Barcode;

/// <summary>
/// Deletes a Barcode rule part.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class DeleteBarcodeRulePart
    : AppCommandBase<DeleteBarcodeRulePart, DeleteBarcodeRulePart.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteBarcodeRulePart(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteBarcodeRulePart.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Barcode rule part to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Barcode rule part to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
