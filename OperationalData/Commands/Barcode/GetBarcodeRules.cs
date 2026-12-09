using Opcenter.Sdk.OperationalData.Entitys.Types.BRC_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.Barcode;

/// <summary>
/// Validates a Barcode. Returns, for all rules, the NId and a list of Item Type NIds with their values.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class GetBarcodeRules
    : AppCommandBase<GetBarcodeRules, GetBarcodeRules.Request, GetBarcodeRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetBarcodeRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetBarcodeRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="barcode">
        /// String representing the scanned Barcode. Maximum length: 255
        /// </param>
        public Request(string barcode)
        {
            ArgumentNullException.ThrowIfNull(barcode);

            Barcode = barcode;
        }

        /// <summary>
        /// String representing the scanned Barcode. Maximum length: 255
        /// </summary>
        public string Barcode { get; }
    }

    /// <summary>
    /// The result returned by GetBarcodeRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of rules matching the Barcode.
        /// </summary>
        public List<BarcodeValidationParameterType>? BarcodeValidationList { get; init; }

        /// <summary>
        /// The primary key identifier of the Barcode History.
        /// </summary>
        public Guid? BarcodeHistoryId { get; init; }
    }
}
