namespace Opcenter.Sdk.MasterData.Commands.Barcode;

/// <summary>
/// Moves a Barcode Rule Part up and down within the Rule Part sequence and according to the specified shift
/// value.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class MoveBarcodeRulePart
    : AppCommandBase<MoveBarcodeRulePart, MoveBarcodeRulePart.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MoveBarcodeRulePart(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MoveBarcodeRulePart.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Barcode Rule Part to be moved.
        /// </param>
        /// <param name="shift">
        /// Value for shifting the Barcode Rule Part. A positive value (+1) moves the Barcode Rule Part up,
        /// instead a negative value (-1) moves it down.
        /// </param>
        public Request(Guid id, int shift)
        {
            Id = id;
            Shift = shift;
        }

        /// <summary>
        /// The primary key identifier of the Barcode Rule Part to be moved.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Value for shifting the Barcode Rule Part. A positive value (+1) moves the Barcode Rule Part up,
        /// instead a negative value (-1) moves it down.
        /// </summary>
        public int Shift { get; }
    }
}
