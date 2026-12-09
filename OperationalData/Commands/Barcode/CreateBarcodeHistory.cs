using Opcenter.Sdk.OperationalData.Entitys.Types.BRC_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.Barcode;

/// <summary>
/// Creates the history of a single Barcode reading.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class CreateBarcodeHistory
    : AppCommandBase<CreateBarcodeHistory, CreateBarcodeHistory.Request, CreateBarcodeHistory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBarcodeHistory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBarcodeHistory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="barcode">
        /// Represents the scanned Barcode. Maximum length: 2500
        /// </param>
        /// <param name="timestamp">
        /// Indicates when the barcode has been read.
        /// </param>
        /// <param name="validationCheckHistoryParameterType">
        /// Set of values representing the validation of each rule applied to the Barcode.
        /// </param>
        public Request(
            string barcode,
            DateTimeOffset timestamp,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.BRC_OP.Contracts.ValidationCheckHistoryParameterType> validationCheckHistoryParameterType)
        {
            ArgumentNullException.ThrowIfNull(barcode);
            ArgumentNullException.ThrowIfNull(validationCheckHistoryParameterType);

            Barcode = barcode;
            Timestamp = timestamp;
            ValidationCheckHistoryParameterType = validationCheckHistoryParameterType;
        }

        /// <summary>
        /// Represents the scanned Barcode. Maximum length: 2500
        /// </summary>
        public string Barcode { get; }

        /// <summary>
        /// Indicates when the barcode has been read.
        /// </summary>
        public DateTimeOffset Timestamp { get; }

        /// <summary>
        /// Set of values representing the validation of each rule applied to the Barcode.
        /// </summary>
        public List<ValidationCheckHistoryParameterType> ValidationCheckHistoryParameterType { get; }
    }

    /// <summary>
    /// The result returned by CreateBarcodeHistory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Barcode History.
        /// </summary>
        public Guid? BarcodeHistoryId { get; init; }
    }
}
